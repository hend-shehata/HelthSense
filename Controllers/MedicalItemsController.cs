using HealthSense.Data;
using HealthSense.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HealthSense.Controllers;

[ApiController]
[Route("api/medical-items")]
public class MedicalItemsController(AppDbContext db) : ControllerBase
{
    // GET /api/medical-items?type=Disease | Medicine | Allergy
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] MedicalItemType? type)
    {
        var q = db.MedicalItems.AsNoTracking();
        if (type.HasValue) q = q.Where(i => i.Type == type.Value);

        var list = await q.OrderBy(i => i.Name)
            .Select(i => new { i.Id, Type = i.Type.ToString(), i.Name })
            .ToListAsync();
        return Ok(list);
    }
}