using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using HealthSense.DTOs;
using HealthSense.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthSense.Controllers;

[ApiController]
[Route("api/monitoring")]
[Authorize]
public class MonitoringController(IMonitoringService monitoring) : ControllerBase
{
    private Guid? GetUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier)
                  ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        return Guid.TryParse(raw, out var id) ? id : null;
    }

    private IActionResult MapError<T>(MonitoringActionResult<T> res) => res.Error switch
    {
        MonitoringError.Forbidden => Forbid(),
        MonitoringError.NotFound => NotFound(new { error = res.Error.ToString(), message = res.Message }),
        MonitoringError.DuplicateRequest => Conflict(new { error = res.Error.ToString(), message = res.Message }),
        MonitoringError.MaxMonitorsReached => BadRequest(new { error = res.Error.ToString(), message = res.Message }),
        MonitoringError.InvalidState => BadRequest(new { error = res.Error.ToString(), message = res.Message }),
        MonitoringError.CannotMonitorSelf => BadRequest(new { error = res.Error.ToString(), message = res.Message }),
        _ => BadRequest(new { message = res.Message })
    };

    [HttpPost("requests/by-code")]
    public async Task<IActionResult> SendByCode([FromBody] SendMonitorRequestDto dto)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        var res = await monitoring.SendRequestToMonitorByCodeAsync(userId.Value, dto);
        if (res.Error != MonitoringError.None) return MapError(res);

        return Ok(new { requestId = res.Data, message = res.Message });
    }

    [HttpPost("requests/by-patient-code")]
    public async Task<IActionResult> SendByPatientCode([FromBody] SendPatientRequestDto dto)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        var res = await monitoring.SendRequestToPatientByCodeAsync(userId.Value, dto);
        if (res.Error != MonitoringError.None) return MapError(res);

        return Ok(new { requestId = res.Data, message = res.Message });
    }

    [HttpGet("requests/incoming")]
    public async Task<IActionResult> GetIncoming()
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        var res = await monitoring.GetIncomingRequestsAsync(userId.Value);
        if (res.Error != MonitoringError.None) return MapError(res);

        return Ok(res.Data);
    }

    [HttpPost("requests/{id:guid}/respond")]
    public async Task<IActionResult> Respond([FromRoute] Guid id, [FromBody] RespondMonitoringRequestDto dto)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        var res = await monitoring.RespondToIncomingRequestAsync(userId.Value, id, dto.Accept);
        if (res.Error != MonitoringError.None) return MapError(res);

        return Ok(new { message = res.Message });
    }

    [HttpGet("monitor/requests")]
    public async Task<IActionResult> GetMonitorRequests()
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        var res = await monitoring.GetMonitorRequestsAsync(userId.Value);
        if (res.Error != MonitoringError.None) return MapError(res);

        return Ok(res.Data);
    }

    [HttpGet("monitor/patients")]
    public async Task<IActionResult> GetMonitorPatients()
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        var res = await monitoring.GetMonitorPatientsAsync(userId.Value);
        if (res.Error != MonitoringError.None) return MapError(res);

        return Ok(res.Data);
    }

    [HttpDelete("links/{relationshipId:guid}")]
    public async Task<IActionResult> Unlink([FromRoute] Guid relationshipId)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        var res = await monitoring.RemoveLinkAsync(userId.Value, relationshipId);
        if (res.Error != MonitoringError.None) return MapError(res);

        return Ok(new { message = res.Message });
    }
}