using GhostPayroll.Api.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GhostPayroll.Api.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<PayrollPeriod> PayrollPeriods => Set<PayrollPeriod>();
    public DbSet<Payslip> Payslips => Set<Payslip>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<Employee>()
            .HasIndex(x => x.EmployeeNo)
            .IsUnique();

        b.Entity<Payslip>()
            .HasIndex(x => new { x.EmployeeId, x.PayrollPeriodId })
            .IsUnique();

        // Soft hints for perf
        b.Entity<Employee>().Property(e => e.Department).HasMaxLength(100);
        b.Entity<Notification>().Property(n => n.Type).HasMaxLength(20);
        b.Entity<PayrollPeriod>().HasIndex(p => new { p.Year, p.Month }).IsUnique();
    }
}
