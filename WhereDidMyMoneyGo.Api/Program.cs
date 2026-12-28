using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Serilog;
using WhereDidMyMoneyGo.Api.Core.Extensions;
using WhereDidMyMoneyGo.Api.Data;

// Load the .env file before the builder is created, so the
// environment variables are available when configuration is read.
Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.AddApplicationLogging();

string connectionString = builder.Configuration.GetRequiredConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddRepositories();
builder.Services.AddApplicationServices();
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddCapabilityAuthorization();
builder.Services.AddFrontendCors(builder.Configuration);
builder.Services.AddGlobalExceptionHandling();

builder.Services.AddControllers();
builder.Services.AddSwaggerDocumentation();

var app = builder.Build();

// First in the pipeline so it catches exceptions from everything after it
app.UseExceptionHandler();

app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Where Did My Money Go API v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

app.UseCors();

// Order matters: Authentication (who you are) before Authorization (what you can do)
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

try
{
    Log.Information("Starting WhereDidMyMoneyGo API");

    await DatabaseSeeder.SeedAdminAsync(app.Services);

    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    await Log.CloseAndFlushAsync();
}   