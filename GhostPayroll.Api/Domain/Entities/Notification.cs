namespace GhostPayroll.Api.Domain.Entities;
public class Notification
{
    public int Id { get; set; }
    public int? EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public string Message { get; set; } = default!;
    public string Type { get; set; } = "Info"; // Info/Warning/Critical
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
