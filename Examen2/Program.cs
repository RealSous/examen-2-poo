using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Examen2.Database;
using Examen2.Services.Empleados;
using Examen2.Services.Planillas;
using Examen2.Services.DetallesPlanilla;

var builder = WebApplication.CreateBuilder(args);

// Configuramos la base de datos
builder.Services.AddDbContext<Examen2DbContext>(options =>
 options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddTransient<IEmpleadoService, EmpleadoService>();
builder.Services.AddTransient<IPlanillaService, PlanillaService>();
builder.Services.AddTransient<IDetallePlanillaService, DetallePlanillaService>();


builder.Services.AddOpenApi();

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
