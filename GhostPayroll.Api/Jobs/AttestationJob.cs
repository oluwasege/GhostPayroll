using GhostPayroll.Api.Data;
using GhostPayroll.Api.Domain.Entities;
using GhostPayroll.Api.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace GhostPayroll.Api.Jobs;

public class AttestationJob
{
    private readonly AppDbContext _db;
    private readonly IHubContext<NotifyHub> _hub;

    public AttestationJob(AppDbContext db, IHubContext<NotifyHub> hub) => (_db, _hub) = (db, hub);

    public async Task SendReminders()
    {
        var due = await _db.Employees.Include(e => e.AppUser)
            .Where(e => e.Status == Domain.Enums.EmployeeStatus.Active &&
                        (e.AttestationDueAt == null || e.AttestationDueAt <= DateTime.UtcNow))
            .ToListAsync();

        foreach (var e in due)
        {
            _db.Notifications.Add(new Notification
            {
                EmployeeId = e.Id,
                Message = "Please attest your presence for this period.",
                Type = "Warning"
            });

            if (e.AppUserId != null)
                await _hub.Clients.User(e.AppUserId).SendAsync("notify", new { type = "Warning", message = "Please attest your presence." });

            e.FlaggedForReview = true; // flagged until they attest
            e.AttestationDueAt = DateTime.UtcNow.AddDays(7);
        }

        await _db.SaveChangesAsync();
    }
}
