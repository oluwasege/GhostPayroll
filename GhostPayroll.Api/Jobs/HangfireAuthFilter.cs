using Hangfire.Dashboard;

public class HangfireAuthFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        // Simplest: allow local dev; lock down in production behind reverse proxy/auth
        return true;
    }
}
