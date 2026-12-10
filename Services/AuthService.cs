using HealthSense.Data;
using HealthSense.DTOs;
using HealthSense.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using Monitor = HealthSense.Models.Monitor;

namespace HealthSense.Services;

public enum AuthError { None, InvalidCredentials, AccountDisabled, InvalidToken, AccountNotFound }
public record ExternalProfile(string Provider, string Email, string? FullName);
public record AuthResult(AuthResponse? Data, AuthError Error = AuthError.None, ExternalProfile? Profile = null);

public enum RegisterError { None, EmailTaken, InvalidBirthDate, InvalidMedicalItems, MonitorNotFound, PatientNotFound, InvalidRelationship, Conflict }
public record RegisterResult(AuthResponse? Data, RegisterError Error = RegisterError.None);

public interface IAuthService
{
    Task<AuthResult> LoginAsync(LoginRequest r);
    Task<AuthResult> ExternalLoginAsync(ExternalLoginRequest r);
    Task<AuthResult> RefreshAsync(string refreshToken);
    Task LogoutAsync(string refreshToken);
    Task ForgotPasswordAsync(string email);
    Task<AuthError> ResetPasswordAsync(string token, string newPassword);
    Task<UserSummaryDto?> GetMeAsync(Guid userId);
    Task<RegisterResult> RegisterPatientAsync(RegisterPatientDto r);
    Task<RegisterResult> RegisterMonitorAsync(RegisterMonitorDto r);
}

public class AuthService(AppDbContext db, ITokenService tokens, IPasswordHasher<User> hasher,
    IExternalTokenValidator external, IEmailSender email, IConfiguration config) : IAuthService
{
    private const string Active = "Active";
    private static string Norm(string e) => e.Trim().ToLowerInvariant();

    // ===================== Login =====================
    public async Task<AuthResult> LoginAsync(LoginRequest r)
    {
        var mail = Norm(r.Email);
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == mail);

        if (user is null || string.IsNullOrEmpty(user.PasswordHash))
        {
            hasher.HashPassword(new User(), r.Password);   // نفس الزمن تقريباً، عشان محدش يعرف إن الإيميل مش موجود
            return new(null, AuthError.InvalidCredentials);
        }

        var check = hasher.VerifyHashedPassword(user, user.PasswordHash, r.Password);
        if (check == PasswordVerificationResult.Failed) return new(null, AuthError.InvalidCredentials);
        if (check == PasswordVerificationResult.SuccessRehashNeeded)
            user.PasswordHash = hasher.HashPassword(user, r.Password);

        if (user.AccountStatus != Active) return new(null, AuthError.AccountDisabled);
        return new(await IssueAsync(user, r.RememberMe));
    }

    // ===================== Register (Patient) =====================
    public async Task<RegisterResult> RegisterPatientAsync(RegisterPatientDto r)
    {
        var mail = Norm(r.Email);
        if (await db.Users.AnyAsync(u => u.Email == mail))
            return new(null, RegisterError.EmailTaken);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var birth = r.BirthDate!.Value;
        if (birth > today || birth < today.AddYears(-120))
            return new(null, RegisterError.InvalidBirthDate);

        // كل id لازم يكون موجود ومن النوع الصح (مرض / دواء / حساسية)
        var itemIds = r.DiseaseIds.Concat(r.MedicineIds).Concat(r.AllergyIds).Distinct().ToList();
        var items = await db.MedicalItems.Where(i => itemIds.Contains(i.Id)).ToDictionaryAsync(i => i.Id);
        bool Valid(IEnumerable<Guid> ids, MedicalItemType t) =>
            ids.All(id => items.TryGetValue(id, out var it) && it.Type == t);
        if (!Valid(r.DiseaseIds, MedicalItemType.Disease) ||
            !Valid(r.MedicineIds, MedicalItemType.Medicine) ||
            !Valid(r.AllergyIds, MedicalItemType.Allergy))
            return new(null, RegisterError.InvalidMedicalItems);

        // المراقب (لو المريض دوس Add)
        Monitor? targetMonitor = null;
        if (!string.IsNullOrWhiteSpace(r.MonitorCode))
        {
            var code = r.MonitorCode.Trim().ToUpperInvariant();
            targetMonitor = await db.Monitors
                .FirstOrDefaultAsync(m => m.User.UserCode == code && m.User.AccountStatus == Active);
            if (targetMonitor is null) return new(null, RegisterError.MonitorNotFound);
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            UserCode = await NewUserCodeAsync(),
            FullName = r.FullName.Trim(),
            Email = mail,
            Phone = r.Phone.Trim(),
            BirthDate = birth,
            Gender = r.Gender
        };
        user.PasswordHash = hasher.HashPassword(user, r.Password);

        // كل مستخدم بياخد الصفتين (مريض ومراقب) من أول تسجيل
        var patient = new Patient
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            HeightCm = r.HeightCm,
            WeightKg = r.WeightKg,
            BloodType = r.BloodType?.ToUpperInvariant()
        };
        db.Users.Add(user);
        db.Patients.Add(patient);
        db.Monitors.Add(new Monitor { Id = Guid.NewGuid(), UserId = user.Id });

        foreach (var id in itemIds)
            db.PatientMedicalItems.Add(new PatientMedicalItem { PatientId = patient.Id, ItemId = id });

        if (targetMonitor is not null)
            db.MonitoringRelationships.Add(new MonitoringRelationship
            {
                Id = Guid.NewGuid(),
                PatientId = patient.Id,
                MonitorId = targetMonitor.Id,
                RequestedBy = RequestSender.Patient,
                Status = RelationshipStatus.Pending,
                RelationshipType = r.MonitorRelationshipType?.Trim(),
                ExpiresAt = DateTime.UtcNow.AddDays(config.GetValue("Monitoring:RequestExpiryDays", 7))
            });

        try { await db.SaveChangesAsync(); }          // حفظ واحد = كله أو مفيش
        catch (DbUpdateException) { return new(null, RegisterError.Conflict); }

        return new(await IssueAsync(user, persistent: false));   // دخول تلقائي بعد التسجيل
    }

    public async Task<RegisterResult> RegisterMonitorAsync(RegisterMonitorDto r)
    {
        var mail = Norm(r.Email);
        if (await db.Users.AnyAsync(u => u.Email == mail))
            return new(null, RegisterError.EmailTaken);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var birth = r.BirthDate!.Value;
        if (birth > today || birth < today.AddYears(-120))
            return new(null, RegisterError.InvalidBirthDate);

        var relType = RelationshipTypes.All.FirstOrDefault(x =>
            x.Equals(r.RelationshipType.Trim(), StringComparison.OrdinalIgnoreCase));
        if (relType is null) return new(null, RegisterError.InvalidRelationship);

        // المريض اللي هيتبعتله الطلب
        var code = r.PatientCode.Trim().ToUpperInvariant();
        var targetPatient = await db.Patients
            .FirstOrDefaultAsync(p => p.User.UserCode == code && p.User.AccountStatus == Active);
        if (targetPatient is null) return new(null, RegisterError.PatientNotFound);

        var user = new User
        {
            Id = Guid.NewGuid(),
            UserCode = await NewUserCodeAsync(),
            FullName = r.FullName.Trim(),
            Email = mail,
            Phone = r.Phone.Trim(),
            BirthDate = birth,
            Gender = r.Gender
        };
        user.PasswordHash = hasher.HashPassword(user, r.Password);

        // كل مستخدم بياخد الصفتين، وملف المريض هنا فاضي ويتملى بعدين لو احتاجه
        var monitor = new Monitor { Id = Guid.NewGuid(), UserId = user.Id };
        db.Users.Add(user);
        db.Patients.Add(new Patient { Id = Guid.NewGuid(), UserId = user.Id });
        db.Monitors.Add(monitor);

        db.MonitoringRelationships.Add(new MonitoringRelationship
        {
            Id = Guid.NewGuid(),
            PatientId = targetPatient.Id,
            MonitorId = monitor.Id,
            RequestedBy = RequestSender.Monitor,
            Status = RelationshipStatus.Pending,
            RelationshipType = relType,
            LivesWithPatient = r.LivesWithPatient!.Value,
            ExpiresAt = DateTime.UtcNow.AddDays(config.GetValue("Monitoring:RequestExpiryDays", 7))
        });

        try { await db.SaveChangesAsync(); }          // حفظ واحد = كله أو مفيش
        catch (DbUpdateException) { return new(null, RegisterError.Conflict); }

        return new(await IssueAsync(user, persistent: false));   // دخول تلقائي
    }

    private async Task<string> NewUserCodeAsync()
    {
        for (var i = 0; i < 10; i++)
        {
            var code = $"HS-{RandomNumberGenerator.GetInt32(0, 1_000_000):D6}";
            if (!await db.Users.AnyAsync(u => u.UserCode == code)) return code;
        }
        throw new InvalidOperationException("Could not generate a unique user code.");
    }

    // ===================== External (Google / Apple) =====================
    public async Task<AuthResult> ExternalLoginAsync(ExternalLoginRequest r)
    {
        var id = await external.ValidateAsync(r.Provider, r.IdToken);
        if (id is null) return new(null, AuthError.InvalidToken);

        var link = await db.ExternalLogins.Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Provider == id.Provider && x.ProviderUserId == id.Subject);
        var user = link?.User;

        // حساب موجود بنفس الإيميل: بنربطه (بشرط إن المزوّد مأكّد الإيميل)
        if (user is null && id.EmailVerified && !string.IsNullOrEmpty(id.Email))
        {
            var mail = Norm(id.Email);
            user = await db.Users.FirstOrDefaultAsync(u => u.Email == mail);
            if (user is not null)
                db.ExternalLogins.Add(new ExternalLogin
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    Provider = id.Provider,
                    ProviderUserId = id.Subject
                });
        }

        // مفيش حساب: الفرونت يوديه لصفحة التسجيل ببيانات جاهزة
        if (user is null)
            return new(null, AuthError.AccountNotFound,
                new ExternalProfile(id.Provider, id.Email ?? "", id.Name ?? r.FullName));

        if (user.AccountStatus != Active) return new(null, AuthError.AccountDisabled);
        return new(await IssueAsync(user, r.RememberMe));
    }

    // ===================== Refresh / Logout =====================
    public async Task<AuthResult> RefreshAsync(string refreshToken)
    {
        var hash = tokens.Hash(refreshToken);
        var t = await db.RefreshTokens.Include(x => x.User).FirstOrDefaultAsync(x => x.TokenHash == hash);
        if (t is null) return new(null, AuthError.InvalidToken);

        if (t.RevokedAt is not null)            // توكن اتستخدم قبل كده = احتمال سرقة، نقفل كل جلسات المستخدم
        {
            await RevokeAllAsync(t.UserId);
            return new(null, AuthError.InvalidToken);
        }
        if (t.ExpiresAt <= DateTime.UtcNow || t.User.AccountStatus != Active)
            return new(null, AuthError.InvalidToken);

        t.RevokedAt = DateTime.UtcNow;          // rotation: القديم يتلغي ويتعمل جديد
        return new(await IssueAsync(t.User, t.IsPersistent));
    }

    public async Task LogoutAsync(string refreshToken)
    {
        var hash = tokens.Hash(refreshToken);
        var t = await db.RefreshTokens.FirstOrDefaultAsync(x => x.TokenHash == hash && x.RevokedAt == null);
        if (t is null) return;
        t.RevokedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
    }

    // ===================== Password reset =====================
    public async Task ForgotPasswordAsync(string emailAddress)
    {
        var mail = Norm(emailAddress);
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == mail);
        if (user is null || user.AccountStatus != Active) return;   // نفس الرد في الحالتين

        var (raw, hash) = tokens.CreateOpaqueToken();
        db.PasswordResetTokens.Add(new PasswordResetToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = hash,
            ExpiresAt = DateTime.UtcNow.AddMinutes(30)
        });
        await db.SaveChangesAsync();

        var link = $"{config["Frontend:BaseUrl"]}/reset-password?token={Uri.EscapeDataString(raw)}";
        await email.SendAsync(user.Email, "Reset your HealthSense password",
            $"Hi {user.FullName},\nUse this link to reset your password (valid for 30 minutes):\n{link}");
    }

    public async Task<AuthError> ResetPasswordAsync(string token, string newPassword)
    {
        var hash = tokens.Hash(token);
        var t = await db.PasswordResetTokens.Include(x => x.User).FirstOrDefaultAsync(x => x.TokenHash == hash);
        if (t is null || t.UsedAt is not null || t.ExpiresAt <= DateTime.UtcNow) return AuthError.InvalidToken;

        t.User.PasswordHash = hasher.HashPassword(t.User, newPassword);
        t.UsedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        await RevokeAllAsync(t.UserId);          // خروج من كل الأجهزة بعد تغيير الباسورد
        return AuthError.None;
    }

    // ===================== Me =====================
    public async Task<UserSummaryDto?> GetMeAsync(Guid userId)
    {
        var u = await db.Users.FindAsync(userId);
        return u is null ? null : ToSummary(u);
    }

    // ===================== Helpers =====================
    private async Task<AuthResponse> IssueAsync(User user, bool persistent)
    {
        var (access, accessExp) = tokens.CreateAccessToken(user);
        var (raw, hash) = tokens.CreateOpaqueToken();
        var days = persistent ? config.GetValue("Auth:RefreshDaysRemember", 30)
                              : config.GetValue("Auth:RefreshDaysSession", 1);
        var refreshExp = DateTime.UtcNow.AddDays(days);

        db.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = hash,
            IsPersistent = persistent,
            ExpiresAt = refreshExp
        });
        await db.SaveChangesAsync();

        return new AuthResponse
        {
            AccessToken = access,
            AccessTokenExpiresAt = accessExp,
            RefreshToken = raw,
            RefreshTokenExpiresAt = refreshExp,
            User = ToSummary(user)
        };
    }

    private Task RevokeAllAsync(Guid userId) =>
        db.RefreshTokens.Where(x => x.UserId == userId && x.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.RevokedAt, DateTime.UtcNow));

    private static UserSummaryDto ToSummary(User u) => new()
    {
        Id = u.Id,
        UserCode = u.UserCode,
        FullName = u.FullName,
        Email = u.Email,
        Role = u.Role.ToString()
    };

  
}