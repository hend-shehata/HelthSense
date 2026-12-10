using System.Security.Claims;
using HealthSense.DTOs;
using HealthSense.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HealthSense.Controllers;

[ApiController]
[Route("api/auth")]
[EnableRateLimiting("auth")]
public class AuthController(IAuthService auth) : ControllerBase
{
    // ===================== Register =====================

    [HttpPost("register/patient")]
    public async Task<IActionResult> RegisterPatient(RegisterPatientDto dto)
    {
        var res = await auth.RegisterPatientAsync(dto);

        return res.Error switch
        {
            RegisterError.None => StatusCode(StatusCodes.Status201Created, res.Data),

            RegisterError.EmailTaken => Conflict(new
            {
                code = "email_taken",
                field = "email",
                message = "This email is already registered."
            }),

            RegisterError.InvalidBirthDate => BadRequest(new
            {
                code = "invalid_birth_date",
                field = "birthDate",
                message = "Birth date is not valid."
            }),

            RegisterError.InvalidMedicalItems => BadRequest(new
            {
                code = "invalid_medical_items",
                message = "One or more selected medical items are invalid."
            }),

            RegisterError.MonitorNotFound => BadRequest(new
            {
                code = "monitor_not_found",
                field = "monitorCode",
                message = "No active user found with this code."
            }),

            _ => Conflict(new
            {
                code = "conflict",
                message = "Could not complete registration. Please try again."
            })
        };
    }

    [HttpPost("register/monitor")]
    public async Task<IActionResult> RegisterMonitor(RegisterMonitorDto dto)
    {
        var res = await auth.RegisterMonitorAsync(dto);

        return res.Error switch
        {
            RegisterError.None => StatusCode(StatusCodes.Status201Created, res.Data),

            RegisterError.EmailTaken => Conflict(new
            {
                code = "email_taken",
                field = "email",
                message = "This email is already registered."
            }),

            RegisterError.InvalidBirthDate => BadRequest(new
            {
                code = "invalid_birth_date",
                field = "birthDate",
                message = "Birth date is not valid."
            }),

            RegisterError.InvalidRelationship => BadRequest(new
            {
                code = "invalid_relationship",
                field = "relationshipType",
                message = "Invalid relationship type."
            }),

            RegisterError.PatientNotFound => BadRequest(new
            {
                code = "patient_not_found",
                field = "patientCode",
                message = "No active patient found with this ID."
            }),

            _ => Conflict(new
            {
                code = "conflict",
                message = "Could not complete registration. Please try again."
            })
        };
    }

    // ===================== Login / Tokens =====================

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest r) => Map(await auth.LoginAsync(r));

    [HttpPost("external")]
    public async Task<IActionResult> External(ExternalLoginRequest r) => Map(await auth.ExternalLoginAsync(r));

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshRequest r) => Map(await auth.RefreshAsync(r.RefreshToken));

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshRequest r)
    {
        await auth.LogoutAsync(r.RefreshToken);
        return NoContent();
    }

    // ===================== Password Reset =====================

    [HttpPost("forgot-password")]
    public async Task<IActionResult> Forgot(ForgotPasswordRequest r)
    {
        await auth.ForgotPasswordAsync(r.Email);
        return Ok(new { message = "If the email exists, a reset link has been sent." });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> Reset(ResetPasswordRequest r)
    {
        var error = await auth.ResetPasswordAsync(r.Token, r.NewPassword);

        return error == AuthError.None
            ? Ok(new { message = "Password updated. Please log in." })
            : BadRequest(new
            {
                code = "invalid_token",
                message = "The reset link is invalid or expired."
            });
    }

    // ===================== Current User =====================

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized();

        var user = await auth.GetMeAsync(userId);
        return user is null ? NotFound() : Ok(user);
    }

    // ===================== Helpers =====================

    private IActionResult Map(AuthResult result) => result.Error switch
    {
        AuthError.None => Ok(result.Data),

        AuthError.InvalidCredentials => Unauthorized(new
        {
            code = "invalid_credentials",
            message = "Invalid email or password."
        }),

        AuthError.AccountDisabled => StatusCode(403, new
        {
            code = "account_disabled",
            message = "This account is disabled."
        }),

        AuthError.InvalidToken => Unauthorized(new
        {
            code = "invalid_token",
            message = "Invalid or expired token."
        }),

        AuthError.AccountNotFound => NotFound(new
        {
            code = "account_not_found",
            message = "No account found. Please create one.",
            profile = result.Profile
        }),

        _ => BadRequest()
    };
}