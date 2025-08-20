using GhostPayroll.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace GhostPayroll.Api.Jobs;

public class PayrollJob
{
    private readonly AppDbContext _db;
    private readonly ILogger<PayrollJob> _log;

    public PayrollJob(AppDbContext db, ILogger<PayrollJob> log) => (_db, _log) = (db, log);

    public async Task GenerateMonthlyPayroll()
    {
        var now = DateTime.UtcNow;
        var year = now.Year;
        var month = now.Month;

        _log.LogInformation("Auto payroll generation for {Year}-{Month}", year, month);

        // delegate to the controller logic or replicate here
        // Here we call the same logic as controller would (simplified)
        var existing = await _db.PayrollPeriods.FirstOrDefaultAsync(p => p.Year == year && p.Month == month);
        if (existing == null)
        {
            var start = new DateTime(year, month, 1);
            var end = start.AddMonths(1).AddDays(-1);
            _db.PayrollPeriods.Add(new Domain.Entities.PayrollPeriod { Year = year, Month = month, Start = start, End = end, IsClosed = false });
            await _db.SaveChangesAsync();
        }
    }
}
