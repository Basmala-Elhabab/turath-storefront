using Turath.Data;
using Turath.Endpoints;
using Turath.Services;

var rootDir = Directory.GetCurrentDirectory();
var config = AppConfig.Load(rootDir);

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(config.AppPort);
    if (config.EnableHttpsRedirect)
    {
        options.ListenLocalhost(config.HttpsPort, listenOptions => listenOptions.UseHttps());
    }
});

builder.Services.AddSingleton(config);
builder.Services.AddSingleton<DbService>();
builder.Services.AddSingleton<SecurityService>();

var app = builder.Build();

// Initialize SQLite schema and seed data cleanly on startup
var dbService = app.Services.GetRequiredService<DbService>();
DbInitializer.Initialize(rootDir, dbService, config);

// Security response headers (Section 10 D4)
app.Use(async (ctx, next) =>
{
    ctx.Response.Headers["X-Content-Type-Options"] = "nosniff";
    ctx.Response.Headers["X-Frame-Options"] = "DENY";
    ctx.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    ctx.Response.Headers["Content-Security-Policy"] =
        "default-src 'self'; " +
        "style-src 'self' 'unsafe-inline' https://fonts.googleapis.com; " +
        "font-src 'self' https://fonts.gstatic.com; " +
        "img-src 'self' data:; " +
        "script-src 'self';";
    await next();
});

// Safe global exception handler (never leak stack traces or DB internals to clients)
app.UseExceptionHandler(errApp =>
{
    errApp.Run(async ctx =>
    {
        ctx.Response.StatusCode = 500;
        ctx.Response.ContentType = "application/json";
        await ctx.Response.WriteAsJsonAsync(new { error = "An unexpected server error occurred. Please try again." });
    });
});

if (config.EnableHttpsRedirect)
{
    app.UseHttpsRedirection();
}

app.UseDefaultFiles();
app.UseStaticFiles();

// Health check endpoint
app.MapGet("/api/health", () => Results.Ok(new { status = "healthy", env = config.AppEnv }));

// Map modular domain endpoints
AuthEndpoints.Map(app);
AccountEndpoints.Map(app);
CatalogEndpoints.Map(app);
OrderEndpoints.Map(app);
AdminEndpoints.Map(app, rootDir);

app.Run();
