using GhostPayroll.Api.Domain.Enums;

namespace GhostPayroll.Api.Domain.Entities;
public class Employee
{
    public int Id { get; set; }
    public string EmployeeNo { get; set; } = default!;
    public string? AppUserId { get; set; }
    public AppUser? AppUser { get; set; }
    public string Department { get; set; } = "General";
    public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;

    public DateTime? LastAttestationAt { get; set; }
    public DateTime? AttestationDueAt { get; set; }
    public bool FlaggedForReview { get; set; }
}
