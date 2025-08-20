using GhostPayroll.Api.Data;
using GhostPayroll.Api.Domain.Entities;
using GhostPayroll.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GhostPayroll.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,HR,Manager")]
public class EmployeesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly UserManager<AppUser> _userMgr;

    public EmployeesController(AppDbContext db, UserManager<AppUser> um) => (_db, _userMgr) = (db, um);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmployeeVm>>> List()
    {
        var q = _db.Employees.AsNoTracking()
            .Select(e => new EmployeeVm(e.Id, e.EmployeeNo, e.AppUser!.FullName ?? e.AppUser.Email!,
                e.Department, e.Status.ToString(), e.LastAttestationAt, e.FlaggedForReview));

        return Ok(await q.ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateEmployeeDto dto)
    {
        var user = new AppUser { Email = dto.Email, UserName = dto.Email, FullName = dto.FullName, EmailConfirmed = true };
        var result = await _userMgr.CreateAsync(user, "Temp#12345"); // force reset later
        if (!result.Succeeded) return BadRequest(result.Errors);

        await _userMgr.AddToRoleAsync(user, "Employee");

        var emp = new Employee
        {
            EmployeeNo = dto.EmployeeNo,
            AppUserId = user.Id,
            Department = dto.Department,
            LastAttestationAt = null,
            AttestationDueAt = DateTime.UtcNow.AddDays(7)
        };
        _db.Employees.Add(emp);

        // store default comp in a light way (you could normalize into a Comp table if preferred)
        // using Payslip defaults at payroll time (Basic/Housing/Transport/Allowances) – see PayrollJob

        await _db.SaveChangesAsync();
        return Ok();
    }

    [HttpPost("{id:int}/attest")]
    [Authorize(Roles = "Employee,Manager,HR,Admin")]
    public async Task<IActionResult> Attest(int id)
    {
        var emp = await _db.Employees.FindAsync(id);
        if (emp == null) return NotFound();
        emp.LastAttestationAt = DateTime.UtcNow;
        emp.FlaggedForReview = false;
        emp.AttestationDueAt = DateTime.UtcNow.AddDays(30);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Thanks! Presence attested." });
    }
}
