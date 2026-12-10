using HealthSense.Data;
using HealthSense.DTOs;
using HealthSense.Models;
using Microsoft.EntityFrameworkCore;
using Monitor = HealthSense.Models.Monitor;

namespace HealthSense.Services;

public enum MonitoringError
{
    None,
    Forbidden,
    NotFound,
    InvalidState,
    DuplicateRequest,
    MaxMonitorsReached,
    CannotMonitorSelf
}

public record MonitoringActionResult<T>(T? Data, MonitoringError Error = MonitoringError.None, string? Message = null);

public record SendPatientRequestDto(
    string PatientCode,
    string? RelationshipType = null,
    bool LivesWithPatient = false
);

public interface IMonitoringService
{
    Task<MonitoringActionResult<Guid>> SendRequestToMonitorByCodeAsync(Guid currentUserId, SendMonitorRequestDto dto);
    Task<MonitoringActionResult<Guid>> SendRequestToPatientByCodeAsync(Guid currentUserId, SendPatientRequestDto dto);
    Task<MonitoringActionResult<List<IncomingMonitoringRequestDto>>> GetIncomingRequestsAsync(Guid currentUserId);
    Task<MonitoringActionResult<bool>> RespondToIncomingRequestAsync(Guid currentUserId, Guid relationshipId, bool accept);
    Task<MonitoringActionResult<List<MonitorRelationshipItemDto>>> GetMonitorRequestsAsync(Guid currentUserId);
    Task<MonitoringActionResult<List<LinkedPatientDto>>> GetMonitorPatientsAsync(Guid currentUserId);
    Task<MonitoringActionResult<bool>> RemoveLinkAsync(Guid currentUserId, Guid relationshipId);
}

public class MonitoringService(AppDbContext db, IConfiguration config) : IMonitoringService
{
    private const string Active = "Active";
    private const int MaxMonitorsPerPatient = 3;

    private async Task<Patient?> GetCurrentPatientAsync(Guid userId) =>
        await db.Patients.Include(p => p.User).FirstOrDefaultAsync(p => p.UserId == userId);

    private async Task<Monitor?> GetCurrentMonitorAsync(Guid userId) =>
        await db.Monitors.Include(m => m.User).FirstOrDefaultAsync(m => m.UserId == userId);

    private async Task<bool> HasActiveOrPendingRelationshipAsync(Guid patientId, Guid monitorId, DateTime now) =>
        await db.MonitoringRelationships.AnyAsync(r =>
            r.PatientId == patientId &&
            r.MonitorId == monitorId &&
            (r.Status == RelationshipStatus.Accepted ||
             (r.Status == RelationshipStatus.Pending && (r.ExpiresAt == null || r.ExpiresAt > now))));

    public async Task<MonitoringActionResult<Guid>> SendRequestToMonitorByCodeAsync(Guid currentUserId, SendMonitorRequestDto dto)
    {
        var patient = await GetCurrentPatientAsync(currentUserId);
        if (patient is null)
            return new(Guid.Empty, MonitoringError.NotFound, "Patient profile not found.");

        var code = dto.MonitorCode.Trim().ToUpperInvariant();
        var monitor = await db.Monitors
            .Include(m => m.User)
            .FirstOrDefaultAsync(m => m.User.UserCode == code && m.User.AccountStatus == Active);

        if (monitor is null)
            return new(Guid.Empty, MonitoringError.NotFound, "Active monitor with this code was not found.");

        if (monitor.UserId == currentUserId)
            return new(Guid.Empty, MonitoringError.CannotMonitorSelf, "You cannot send a monitoring request to yourself.");

        var acceptedCount = await db.MonitoringRelationships
            .CountAsync(r => r.PatientId == patient.Id && r.Status == RelationshipStatus.Accepted);

        if (acceptedCount >= MaxMonitorsPerPatient)
            return new(Guid.Empty, MonitoringError.MaxMonitorsReached, "Patient has already reached the maximum limit of 3 monitors.");

        var now = DateTime.UtcNow;
        if (await HasActiveOrPendingRelationshipAsync(patient.Id, monitor.Id, now))
            return new(Guid.Empty, MonitoringError.DuplicateRequest, "An active or pending relationship already exists with this monitor.");

        var expiryDays = config.GetValue("Monitoring:RequestExpiryDays", 7);
        var rel = new MonitoringRelationship
        {
            Id = Guid.NewGuid(),
            PatientId = patient.Id,
            MonitorId = monitor.Id,
            RequestedBy = RequestSender.Patient,
            Status = RelationshipStatus.Pending,
            RelationshipType = string.IsNullOrWhiteSpace(dto.RelationshipType) ? null : dto.RelationshipType.Trim(),
            LivesWithPatient = dto.LivesWithPatient,
            RequestedAt = now,
            ExpiresAt = now.AddDays(expiryDays)
        };

        db.MonitoringRelationships.Add(rel);
        await db.SaveChangesAsync();

        return new(rel.Id, MonitoringError.None, "Monitoring request sent.");
    }

    public async Task<MonitoringActionResult<Guid>> SendRequestToPatientByCodeAsync(Guid currentUserId, SendPatientRequestDto dto)
    {
        var monitor = await GetCurrentMonitorAsync(currentUserId);
        if (monitor is null)
            return new(Guid.Empty, MonitoringError.NotFound, "Monitor profile not found.");

        var code = dto.PatientCode.Trim().ToUpperInvariant();
        var patient = await db.Patients
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.User.UserCode == code && p.User.AccountStatus == Active);

        if (patient is null)
            return new(Guid.Empty, MonitoringError.NotFound, "Active patient with this code was not found.");

        if (patient.UserId == currentUserId)
            return new(Guid.Empty, MonitoringError.CannotMonitorSelf, "You cannot send a monitoring request to yourself.");

        var acceptedCount = await db.MonitoringRelationships
            .CountAsync(r => r.PatientId == patient.Id && r.Status == RelationshipStatus.Accepted);

        if (acceptedCount >= MaxMonitorsPerPatient)
            return new(Guid.Empty, MonitoringError.MaxMonitorsReached, "Patient has already reached the maximum limit of 3 monitors.");

        var now = DateTime.UtcNow;
        if (await HasActiveOrPendingRelationshipAsync(patient.Id, monitor.Id, now))
            return new(Guid.Empty, MonitoringError.DuplicateRequest, "An active or pending relationship already exists with this patient.");

        var expiryDays = config.GetValue("Monitoring:RequestExpiryDays", 7);
        var rel = new MonitoringRelationship
        {
            Id = Guid.NewGuid(),
            PatientId = patient.Id,
            MonitorId = monitor.Id,
            RequestedBy = RequestSender.Monitor,
            Status = RelationshipStatus.Pending,
            RelationshipType = string.IsNullOrWhiteSpace(dto.RelationshipType) ? null : dto.RelationshipType.Trim(),
            LivesWithPatient = dto.LivesWithPatient,
            RequestedAt = now,
            ExpiresAt = now.AddDays(expiryDays)
        };

        db.MonitoringRelationships.Add(rel);
        await db.SaveChangesAsync();

        return new(rel.Id, MonitoringError.None, "Monitoring request sent.");
    }

    public async Task<MonitoringActionResult<List<IncomingMonitoringRequestDto>>> GetIncomingRequestsAsync(Guid currentUserId)
    {
        var patient = await GetCurrentPatientAsync(currentUserId);
        if (patient is null)
            return new(null, MonitoringError.NotFound, "Patient profile not found.");

        var now = DateTime.UtcNow;
        var items = await db.MonitoringRelationships
            .Where(r =>
                r.PatientId == patient.Id &&
                r.RequestedBy == RequestSender.Monitor &&
                r.Status == RelationshipStatus.Pending &&
                (r.ExpiresAt == null || r.ExpiresAt > now))
            .OrderByDescending(r => r.RequestedAt)
            .Select(r => new IncomingMonitoringRequestDto(
                r.Id,
                r.MonitorId,
                r.Monitor.User.UserCode,
                r.Monitor.User.FullName,
                r.RelationshipType,
                r.LivesWithPatient,
                r.Status.ToString(),
                r.RequestedAt,
                r.ExpiresAt
            ))
            .ToListAsync();

        return new(items);
    }

    public async Task<MonitoringActionResult<bool>> RespondToIncomingRequestAsync(Guid currentUserId, Guid relationshipId, bool accept)
    {
        var patient = await GetCurrentPatientAsync(currentUserId);
        if (patient is null)
            return new(false, MonitoringError.NotFound, "Patient profile not found.");

        var rel = await db.MonitoringRelationships
            .FirstOrDefaultAsync(r => r.Id == relationshipId && r.PatientId == patient.Id);

        if (rel is null)
            return new(false, MonitoringError.NotFound, "Request not found.");

        if (rel.Status != RelationshipStatus.Pending)
            return new(false, MonitoringError.InvalidState, "Only pending requests can be accepted or rejected.");

        if (rel.ExpiresAt.HasValue && rel.ExpiresAt.Value <= DateTime.UtcNow)
            return new(false, MonitoringError.InvalidState, "This request has expired.");

        if (!accept)
        {
            rel.Status = RelationshipStatus.Rejected;
            rel.DecidedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
            return new(true, MonitoringError.None, "Request rejected.");
        }

        var acceptedCount = await db.MonitoringRelationships
            .CountAsync(r => r.PatientId == patient.Id && r.Status == RelationshipStatus.Accepted);

        if (acceptedCount >= MaxMonitorsPerPatient)
            return new(false, MonitoringError.MaxMonitorsReached, "Maximum limit of 3 monitors reached.");

        rel.Status = RelationshipStatus.Accepted;
        rel.DecidedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return new(true, MonitoringError.None, "Request accepted.");
    }

    public async Task<MonitoringActionResult<List<MonitorRelationshipItemDto>>> GetMonitorRequestsAsync(Guid currentUserId)
    {
        var monitor = await GetCurrentMonitorAsync(currentUserId);
        if (monitor is null)
            return new(null, MonitoringError.NotFound, "Monitor profile not found.");

        var list = await db.MonitoringRelationships
            .Where(r => r.MonitorId == monitor.Id)
            .OrderByDescending(r => r.RequestedAt)
            .Select(r => new MonitorRelationshipItemDto(
                r.Id,
                r.PatientId,
                r.Patient.User.UserCode,
                r.Patient.User.FullName,
                r.RelationshipType,
                r.LivesWithPatient,
                r.Status.ToString(),
                r.RequestedAt,
                r.ExpiresAt
            ))
            .ToListAsync();

        return new(list);
    }

    public async Task<MonitoringActionResult<List<LinkedPatientDto>>> GetMonitorPatientsAsync(Guid currentUserId)
    {
        var monitor = await GetCurrentMonitorAsync(currentUserId);
        if (monitor is null)
            return new(null, MonitoringError.NotFound, "Monitor profile not found.");

        var patients = await db.MonitoringRelationships
            .Where(r => r.MonitorId == monitor.Id && r.Status == RelationshipStatus.Accepted)
            .Select(r => new LinkedPatientDto(
                r.Id,
                r.PatientId,
                r.Patient.User.UserCode,
                r.Patient.User.FullName,
                r.RelationshipType,
                r.LivesWithPatient,
                r.DecidedAt ?? r.RequestedAt
            ))
            .ToListAsync();

        return new(patients);
    }

    public async Task<MonitoringActionResult<bool>> RemoveLinkAsync(Guid currentUserId, Guid relationshipId)
    {
        var patient = await GetCurrentPatientAsync(currentUserId);
        var monitor = await GetCurrentMonitorAsync(currentUserId);

        var rel = await db.MonitoringRelationships
            .FirstOrDefaultAsync(r => r.Id == relationshipId);

        if (rel is null)
            return new(false, MonitoringError.NotFound, "Relationship not found.");

        var isPatientSide = patient is not null && rel.PatientId == patient.Id;
        var isMonitorSide = monitor is not null && rel.MonitorId == monitor.Id;

        if (!isPatientSide && !isMonitorSide)
            return new(false, MonitoringError.Forbidden, "You are not allowed to modify this relationship.");

        if (rel.Status != RelationshipStatus.Accepted && rel.Status != RelationshipStatus.Pending)
            return new(false, MonitoringError.InvalidState, "Relationship cannot be revoked in its current status.");

        rel.Status = RelationshipStatus.Revoked;
        rel.DecidedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return new(true, MonitoringError.None, "Monitoring link revoked.");
    }
}