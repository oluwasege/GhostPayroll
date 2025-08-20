using GhostPayroll.Api.Data;
using GhostPayroll.Api.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GhostPayroll.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,HR")]
public class PayrollController : ControllerBase
{
    private readonly AppDbContext _db;
    public PayrollController(AppDbContext db) => _db = db;

    [HttpPost("generate")]
    public async Task<IActionResult> Generate([FromQuery] int year, [FromQuery] int month)
    {
        // Create or reuse period
        var period = await _db.PayrollPeriods.FirstOrDefaultAsync(p => p.Year == year && p.Month == month);
        if (period == null)
        {
            var start = new DateTime(year, month, 1);
            var end = start.AddMonths(1).AddDays(-1);
            period = new PayrollPeriod { Year = year, Month = month, Start = start, End = end, IsClosed = false };
            _db.PayrollPeriods.Add(period);
            await _db.SaveChangesAsync();
        }
        if (period.IsClosed) return BadRequest("Period closed.");

        // Basic ghost-worker rule: exclude flagged/overdue attestations
        var cutoff = DateTime.UtcNow.AddDays(-30);
        var employees = await _db.Employees
            .Include(e => e.AppUser)
            .Where(e => e.Status == Domain.Enums.EmployeeStatus.Active
                     && (e.LastAttestationAt != null && e.LastAttestationAt >= cutoff)
                     && !e.FlaggedForReview)
            .AsNoTracking()
            .ToListAsync();

        // Naive comp defaults (replace with comp tables or HR inputs)
        foreach (var e in employees)
        {
            var ps = new Payslip
            {
                EmployeeId = e.Id,
                PayrollPeriodId = period.Id,
                Basic = 200000m,
                Housing = 50000m,
                Transport = 30000m,
                Allowances = 20000m,
                Deductions = 10000m,
                Tax = 0.1m * (200000m + 50000m + 30000m + 20000m) // 10% demo
            };
            _db.Payslips.Add(ps);
        }

        await _db.SaveChangesAsync();
        return Ok(new { generated = employees.Count });
    }

    [HttpGet("payslips")]
    [Authorize(Roles = "Admin,HR,Manager")]
    public async Task<IActionResult> ListPayslips([FromQuery] int year, [FromQuery] int month)
    {
        var slips = await _db.Payslips
            .Include(p => p.Employee).ThenInclude(e => e.AppUser)
            .Where(p => p.PayrollPeriod.Year == year && p.PayrollPeriod.Month == month)
            .Select(p => new
            {
                p.Id,
                Employee = p.Employee.AppUser!.FullName,
                p.Employee.EmployeeNo,
                p.Basic,
                p.Housing,
                p.Transport,
                p.Allowances,
                p.Deductions,
                p.Tax,
                p.Net,
                p.GeneratedAt
            })
            .AsNoTracking()
            .ToListAsync();

        return Ok(slips);
    }
}
