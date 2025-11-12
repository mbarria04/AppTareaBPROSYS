using api.application.Interfaces;
using api.application.Services;
using api.Data;
using api.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day) // 👈 crea un archivo por día
    .CreateLogger();

builder.Host.UseSerilog();


// Registrar DbContext con la cadena de conexión
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registrar repositorio y servicio
builder.Services.AddScoped<TareaRepository>();
builder.Services.AddScoped<ITareaService, TareaService>();

// 👉 Configuración de CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor",
        policy =>
        {
            policy.WithOrigins("https://localhost:7142") // URL de tu Blazor
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 👉 Activar CORS antes de MapControllers
app.UseCors("AllowBlazor");

app.UseAuthorization();

app.MapControllers();

app.Run();