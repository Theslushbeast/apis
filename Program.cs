using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add EF Core DbContext for MSSQL
builder.Services.AddDbContext<APIs.Data.CtomeDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CtomeDb")));
// Important for CORS. Adding this line because of CORS Policy error
builder.Services.AddCors();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseHttpsRedirection();
// Important for CORS. Adding this line because of CORS Policy error
app.UseCors(builder =>
    builder.WithOrigins("http://localhost:5173")
           .AllowAnyHeader()
           .AllowAnyMethod());

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};


app.MapPost("/login", async (APIs.DTOs.LoginRequest login, APIs.Data.CtomeDbContext db) =>
{
    var account = await db.Accounts
        .FirstOrDefaultAsync(a => a.Username == login.Username && a.Password == login.Password || a.Email == login.Username && a.Password == login.Password);
    if (account == null)
    {
        return Results.Unauthorized();
    }
    return Results.Ok(new { account.RefId, account.Username });
});

app.MapGet("/weatherforecast", () =>
{
    var summaries = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
