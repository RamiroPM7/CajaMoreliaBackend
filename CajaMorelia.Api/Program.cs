// Importamos las capas que necesitamos "conectar"
using CajaMorelia.Application.Contracts;
using CajaMorelia.Application.Services;
using CajaMorelia.Domain;
using CajaMorelia.Infrastructure.Persistence;
using CajaMorelia.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using CajaMorelia.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

// --- 1. Configuración de Servicios (Contenedor de DI) ---

// Añade los controladores (API) al contenedor de servicios.
builder.Services.AddControllers();

// Configuración para Swagger/OpenAPI (documentación de la API)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- ¡AQUÍ CONECTAMOS NUESTRAS CAPAS! ---

// 2. Configurar Entity Framework Core (Infrastructure)
// Le decimos que use SQL Server y le pasamos la "cadena de conexión"
// que leerá desde appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. Registrar nuestros servicios y repositorios (Application e Infrastructure)
// Le decimos: "Cuando un constructor pida IClienteRepository, entrégale ClienteRepository"
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();

// Le decimos: "Cuando un constructor pida IClienteService, entrégale ClienteService"
builder.Services.AddScoped<IClienteService, ClienteService>();


// --- Fin de la conexión de capas ---


var app = builder.Build();

// --- 2. Configuración del Pipeline de HTTP ---

// Habilita Swagger solo en el entorno de desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Redirige HTTP a HTTPS
app.UseHttpsRedirection();

// Debe ir antes de UseAuthorization y MapControllers.
app.UseMiddleware<ApiKeyMiddleware>();

// Habilita la autorización (aquí irá nuestro middleware de API Key después)
app.UseAuthorization();

// Mapea las rutas a los controladores que creamos
app.MapControllers();

// Ejecuta la aplicación
app.Run();