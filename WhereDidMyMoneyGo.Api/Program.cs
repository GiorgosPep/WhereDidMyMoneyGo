using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using WhereDidMyMoneyGo.Api.Data;

// Φόρτωσε το .env πριν φτιαχτεί ο builder, ώστε να είναι διαθέσιμες οι μεταβλητές.
Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

// Πάρε το connection string από το appsettings και αντικατέστησε το placeholder
// με την τιμή της environment variable.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

connectionString = Environment.ExpandEnvironmentVariables(connectionString);

// Το ExpandEnvironmentVariables χειρίζεται %VAR% αλλά όχι ${VAR}, οπότε κάνουμε
// χειροκίνητη αντικατάσταση για ${...} placeholders.
connectionString = System.Text.RegularExpressions.Regex.Replace(
    connectionString,
    @"\$\{([^}]+)\}",
    match =>
    {
        var name = match.Groups[1].Value;
        var value = Environment.GetEnvironmentVariable(name);
        if (string.IsNullOrEmpty(value))
            throw new InvalidOperationException($"Environment variable '{name}' is not set.");
        return value;
    });

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();