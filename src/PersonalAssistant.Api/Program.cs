using Serilog;
using PersonalAssistant.Data;
using PersonalAssistant.Workers;
using Microsoft.EntityFrameworkCore;
using Hangfire;
using Hangfire.PostgreSql;
using System.Net.Sockets;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
// Allow overriding the connection string via environment variable
var envConnection = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
if (!string.IsNullOrEmpty(envConnection))
{
    connectionString = envConnection;
}

// Helper: check whether Postgres host:port is reachable (quick TCP check)

bool IsPostgresReachable(string conn)
{
    try
    {
        var hostMatch = Regex.Match(conn ?? string.Empty, "Host\\s*=\\s*([^;]+)", RegexOptions.IgnoreCase);
        var portMatch = Regex.Match(conn ?? string.Empty, "Port\\s*=\\s*(\\d+)", RegexOptions.IgnoreCase);
        if (!hostMatch.Success) return false;
        var host = hostMatch.Groups[1].Value;
        var port = portMatch.Success ? int.Parse(portMatch.Groups[1].Value) : 5432;
        using var client = new TcpClient();
            var connectTask = client.ConnectAsync(host, port);
            var completed = connectTask.Wait(500);
            return completed && client.Connected;
    }
    catch
    {
        return false;
    }
}

// Prefer Postgres when a reachable connection is available; otherwise use InMemory for local runs
var usePostgres = false;
if (!string.IsNullOrEmpty(connectionString) && IsPostgresReachable(connectionString))
{
    usePostgres = true;
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseNpgsql(connectionString));

    builder.Services.AddHangfire(config =>
        config.UsePostgreSqlStorage(connectionString));
    builder.Services.AddHangfireServer();
}
else
{
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseInMemoryDatabase("PersonalAssistantDev"));
}

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();

// Map Hangfire Dashboard (only when Postgres/Hangfire configured)
if (usePostgres)
{
    app.MapHangfireDashboard("/hangfire");
}

// Map endpoints
app.MapControllers();

// Basic health check endpoint
app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }))
    .WithName("Health Check")
    .WithOpenApi();

// API information endpoint
app.MapGet("/api/info", () => Results.Ok(new 
{ 
    name = "Personal AI Assistant API",
    version = "1.0.0",
    status = "running"
}))
    .WithName("API Info")
    .WithOpenApi();

// Ensure database is created/migrated for Postgres; InMemory doesn't need migration
if (usePostgres)
{
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        dbContext.Database.Migrate();
    }
}

Log.Information("Starting Personal AI Assistant API");
app.Run();
