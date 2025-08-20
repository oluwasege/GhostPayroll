using System.Text;
using GhostPayroll.Api.Data;
using GhostPayroll.Api.Domain.Entities;
using GhostPayroll.Api.Hubs;
using GhostPayroll.Api.Jobs;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// --- Serilog ---
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();
builder.Host.UseSerilog();

// --- DB ---
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Sql")));

// --- Identity ---
builder.Services.AddIdentity<AppUser, IdentityRole>(opt =>
{
    opt.Password.RequiredLength = 8;
    opt.Password.RequireNonAlphanumeric = false;
    opt.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// --- JWT ---
var jwt = builder.Configuration.GetSection("Jwt");
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
  .AddJwtBearer(opt =>
  {
      opt.TokenValidationParameters = new TokenValidationParameters
      {
          ValidateIssuer = true,
          ValidateAudience = true,
          ValidateIssuerSigningKey = true,
          ValidIssuer = jwt["Issuer"],
          ValidAudience = jwt["Audience"],
          IssuerSigningKey = key,
          ClockSkew = TimeSpan.Zero
      };
      opt.Events = new JwtBearerEvents
      {
          OnMessageReceived = context =>
          {
              // allow SignalR access token via query string
              var accessToken = context.Request.Query["access_token"];
              var path = context.HttpContext.Request.Path;
              if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs/notify"))
                  context.Token = accessToken;
              return Task.CompletedTask;
          }
      };
  });

// --- CORS ---
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("frontend", p => p
        .WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials());
});

// --- Controllers ---
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// --- SignalR ---
builder.Services.AddSignalR();

// --- Hangfire ---
builder.Services.AddHangfire(cfg => cfg
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(builder.Configuration.GetConnectionString("Sql"),
        new SqlServerStorageOptions { SchemaName = "hangfire" }));
builder.Services.AddHangfireServer();

// --- App services ---
builder.Services.AddScoped<AttestationJob>();
builder.Services.AddScoped<PayrollJob>();

var app = builder.Build();
app.MapOpenApi();
app.UseSerilogRequestLogging();

app.UseHttpsRedirection();

app.UseCors("frontend");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<NotifyHub>("/hubs/notify");
app.UseHangfireDashboard("/jobs", new DashboardOptions
{
    Authorization = new[] { new HangfireAuthFilter() } // see below
});

// Seed roles & admin
using (var scope = app.Services.CreateScope())
{
    await SeedData.Run(scope.ServiceProvider);
}

// Schedule recurring jobs
var presenceCron = app.Configuration["Presence:ReminderCron"] ?? "0 9 * * MON";
RecurringJob.AddOrUpdate<AttestationJob>("presence-reminder", j => j.SendReminders(), presenceCron);

var payrollCron = app.Configuration["Payroll:MonthlyCron"] ?? "0 3 25 * *";
RecurringJob.AddOrUpdate<PayrollJob>("monthly-payroll", j => j.GenerateMonthlyPayroll(), payrollCron);

app.Run();
