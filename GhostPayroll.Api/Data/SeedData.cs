using GhostPayroll.Api.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GhostPayroll.Api.Data;

public static class SeedData
{
    public static async Task Run(IServiceProvider sp)
    {
        var ctx = sp.GetRequiredService<AppDbContext>();
        await ctx.Database.MigrateAsync();

        var roles = new[] { "Admin", "HR", "Manager", "Employee" };
        var roleMgr = sp.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var r in roles)
            if (!await roleMgr.RoleExistsAsync(r))
                await roleMgr.CreateAsync(new IdentityRole(r));

        var userMgr = sp.GetRequiredService<UserManager<AppUser>>();
        var adminEmail = "admin@ghostpay";
        var admin = await userMgr.Users.FirstOrDefaultAsync(u => u.Email == adminEmail);
        if (admin == null)
        {
            admin = new AppUser { UserName = adminEmail, Email = adminEmail, FullName = "System Admin", EmailConfirmed = true };
            await userMgr.CreateAsync(admin, "Admin#12345"); // change after first login
            await userMgr.AddToRolesAsync(admin, new[] { "Admin" });
        }
    }
}
