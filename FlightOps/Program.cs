using FlightOps.Context;
using FlightOps.Hubs;
using FlightOps.Security;
using FlightOps.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// =======================================================
// DATABASE
// =======================================================
builder.Services.AddDbContext<FlightOpsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// =======================================================
// MVC + RAZOR
// =======================================================
builder.Services.AddControllers(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});
builder.Services.AddRazorPages();

// =======================================================
// AUTHENTICATION
// =======================================================
builder.Services.AddAuthentication("AppAuth")
    .AddCookie("AppAuth", options =>
    {
        options.LoginPath = "/Login";
        options.AccessDeniedPath = "/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    })
    .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthHandler>("ApiKey", _ => { });

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    
    // Add policy for APIs if needed
});

// =======================================================
// SERVICES
// =======================================================
builder.Services.AddHttpClient();

// SAFE SERVICES
builder.Services.AddScoped<RouteValidationService>();

// SEED
builder.Services.AddScoped<InitialDatabaseSeeder>();
builder.Services.AddScoped<FixedRouteInitializer>();
builder.Services.AddScoped<DailyFlightGenerator>();

// LIVE
builder.Services.AddHostedService<LiveFlightUpdater>();
builder.Services.AddHostedService<DataSimulator>(); // New Simulator

// SIGNALR
builder.Services.AddSignalR();

// =======================================================
// SWAGGER
// =======================================================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "FlightOps API",
        Version = "v1"
    });

    c.DocInclusionPredicate((_, api) =>
        api.RelativePath != null && api.RelativePath.StartsWith("api/"));
});

var app = builder.Build();

// =======================================================
// SEED (CRASH-PROOF)
// =======================================================
using (var scope = app.Services.CreateScope())
{
    try
    {
        // 🚀 AUTO-MIGRATE: Ensures tables like 'Users' are created automatically
        var context = scope.ServiceProvider.GetRequiredService<FlightOpsDbContext>();
        await context.Database.MigrateAsync();

        var seeder = scope.ServiceProvider.GetRequiredService<InitialDatabaseSeeder>();
        await seeder.SeedAsync();

        var routes = scope.ServiceProvider.GetRequiredService<FixedRouteInitializer>();
        await routes.EnsureFixedRoutesExistAsync();

        var generator = scope.ServiceProvider.GetRequiredService<DailyFlightGenerator>();
        await generator.GenerateRollingFlightsAsync(seedRandomDisruptions: true);
    }
    catch (Exception ex)
    {
        Console.WriteLine("⚠️ Seed skipped:");
        Console.WriteLine(ex.Message);
    }
}

// =======================================================
// PIPELINE
// =======================================================
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ❌ NO HTTPS REDIRECTION (prevents crash)
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapControllers();
app.MapHub<FlightHub>("/hubs/flightops");

app.Run();
