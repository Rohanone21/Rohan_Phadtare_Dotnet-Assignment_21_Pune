using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add Ocelot
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);
builder.Services.AddOcelot(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

// Simple Ocelot configuration
try
{
    Console.WriteLine("Initializing Ocelot...");
    await app.UseOcelot();
    Console.WriteLine("Ocelot initialized successfully!");
}
catch (Exception ex)
{
    Console.WriteLine($"Ocelot initialization failed: {ex.Message}");
    throw;
}

app.MapControllers();

Console.WriteLine("API Gateway is starting...");
Console.WriteLine("Swagger UI: https://localhost:7180/swagger");
Console.WriteLine("Courses endpoint: https://localhost:7180/courses");
Console.WriteLine("Enrollments endpoint: https://localhost:7180/enrollments");

app.Run("https://localhost:7180");