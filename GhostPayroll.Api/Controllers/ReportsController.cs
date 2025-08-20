using System.Text;
using GhostPayroll.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace GhostPayroll.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,HR,Manager")]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ReportsController(AppDbContext db) => _db = db;

    [HttpGet("payslips/csv")]
    public async Task<IActionResult> PayslipsCsv([FromQuery] int year, [FromQuery] int month)
    {
        var rows = from p in _db.Payslips
                   where p.PayrollPeriod.Year == year && p.PayrollPeriod.Month == month
                   select new { p.Employee.EmployeeNo, p.Employee.AppUser!.FullName, p.Basic, p.Housing, p.Transport, p.Allowances, p.Deductions, p.Tax, p.Net };
        var list = await rows.ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("EmployeeNo,FullName,Basic,Housing,Transport,Allowances,Deductions,Tax,Net");
        foreach (var r in list)
            sb.AppendLine($"{r.EmployeeNo},{r.FullName},{r.Basic},{r.Housing},{r.Transport},{r.Allowances},{r.Deductions},{r.Tax},{r.Net}");

        return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", $"payslips_{year}_{month}.csv");
    }

    [HttpGet("payslips/xlsx")]
    public async Task<IActionResult> PayslipsExcel([FromQuery] int year, [FromQuery] int month)
    {
        //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        using var package = new ExcelPackage();
        var ws = package.Workbook.Worksheets.Add("Payslips");
        ws.Cells[1, 1].LoadFromText("EmployeeNo,FullName,Basic,Housing,Transport,Allowances,Deductions,Tax,Net");

        var rows = await (from p in _db.Payslips
                          where p.PayrollPeriod.Year == year && p.PayrollPeriod.Month == month
                          select new object[]
                          {
                              p.Employee.EmployeeNo, p.Employee.AppUser!.FullName, p.Basic, p.Housing, p.Transport, p.Allowances, p.Deductions, p.Tax, p.Net
                          }).ToListAsync();

        ws.Cells[2, 1].LoadFromArrays(rows);
        var bytes = package.GetAsByteArray();
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"payslips_{year}_{month}.xlsx");
    }
}
