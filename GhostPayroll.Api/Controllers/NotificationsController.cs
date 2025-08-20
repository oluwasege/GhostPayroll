using GhostPayroll.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GhostPayroll.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly AppDbContext _db;
    public NotificationsController(AppDbContext db) => _db = db;

    [HttpGet("{employeeId:int}")]
    public async Task<IActionResult> ForEmployee(int employeeId)
    {
        var list = await _db.Notifications.Where(n => n.EmployeeId == employeeId)
            .OrderByDescending(n => n.CreatedAt).Take(50).AsNoTracking().ToListAsync();
        return Ok(list);
    }
}
