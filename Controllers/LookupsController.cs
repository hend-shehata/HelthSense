using HealthSense.Models;
using Microsoft.AspNetCore.Mvc;

namespace HealthSense.Controllers;

[ApiController]
[Route("api/lookups")]
public class LookupsController : ControllerBase
{
    [HttpGet("relationship-types")]
    public IActionResult RelationshipTypesList() => Ok(RelationshipTypes.All);
}