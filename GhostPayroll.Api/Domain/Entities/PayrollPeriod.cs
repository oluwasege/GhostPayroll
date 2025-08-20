namespace GhostPayroll.Api.Domain.Entities;
public class PayrollPeriod
{
    public int Id { get; set; }
    public int Year { get; set; }
    public int Month { get; set; } // 1-12
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public bool IsClosed { get; set; }
    public ICollection<Payslip> Payslips { get; set; } = new List<Payslip>();
}
