namespace GhostPayroll.Api.DTOs;
public record CreateEmployeeDto(string EmployeeNo, string Email, string FullName, string Department, decimal Basic, decimal Housing, decimal Transport, decimal Allowances);
public record EmployeeVm(int Id, string EmployeeNo, string FullName, string Department, string Status, DateTime? LastAttestationAt, bool FlaggedForReview);
