namespace GhostPayroll.Api.Domain.Entities;
public class Payslip
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = default!;
    public int PayrollPeriodId { get; set; }
    public PayrollPeriod PayrollPeriod { get; set; } = default!;

    public decimal Basic { get; set; }
    public decimal Housing { get; set; }
    public decimal Transport { get; set; }
    public decimal Allowances { get; set; }
    public decimal Deductions { get; set; }
    public decimal Tax { get; set; }
    public decimal Net => Basic + Housing + Transport + Allowances - Deductions - Tax;

    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Generated"; // Generated/Approved/Released
}
