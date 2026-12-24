using UniCore.Api.Authentication;
using UniCore.Api.Endpoints;
using UniCore.Application.Students;
using UniCore.Infrastructure;
using UniCore.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<IStudentService, StudentService>();

builder.Services.AddUmsAuthentication(
    builder.Configuration);

builder.Services.AddUmsRateLimiting();

var app = builder.Build();

if (args.Contains("--bootstrap-admin=true", StringComparer.Ordinal))
{
    if (!app.Environment.IsDevelopment())
    {
        throw new InvalidOperationException(
            "Administrator bootstrap requires Development environment.");
    }

    await IdentityBootstrapper.RunAsync(app.Services);
    return;
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () =>
    Results.Ok(new { status = "Healthy" }))
    .WithName("HealthCheck");

app.MapGet("/health/database", async (
    UniCoreDbContext db,
    CancellationToken cancellationToken) =>
{
    var canConnect = await db.Database.CanConnectAsync(
        cancellationToken);

    return canConnect
        ? Results.Ok(new
        {
            status = "Healthy",
            database = "PostgreSQL"
        })
        : Results.StatusCode(
            StatusCodes.Status503ServiceUnavailable);
})
.WithName("DatabaseHealthCheck");

app.MapAuthenticationEndpoints();

app.MapStudentEndpoints();

app.MapDashboardEndpoints();
app.MapAcademicEndpoints();
app.MapTeacherEndpoints();

app.Run();
