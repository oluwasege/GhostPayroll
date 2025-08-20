using Microsoft.AspNetCore.Identity;

namespace GhostPayroll.Api.Domain.Entities;
public class AppUser : IdentityUser
{
    public string? FullName { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
