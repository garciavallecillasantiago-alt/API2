using FoodPassAPI.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ── Servicios ────────────────────────────────────────────────────────────────
builder.Services.AddControllers();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title   = "FoodPass API",
        Version = "v1",
        Description = "API para la gestión de pedidos, productos y beneficios del comedor FoodPass – SENA"
    });
});

// Base de datos – MySQL con Pomelo
var connectionString = builder.Configuration.GetConnectionString("FoodPassDb");
builder.Services.AddDbContext<ModelContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// ── Pipeline ─────────────────────────────────────────────────────────────────
var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "FoodPass API v1");
    c.RoutePrefix = string.Empty; // Swagger en la raíz "/"
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
