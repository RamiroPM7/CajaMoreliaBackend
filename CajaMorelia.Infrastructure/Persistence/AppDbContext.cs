using CajaMorelia.Domain;
using Microsoft.EntityFrameworkCore;

namespace CajaMorelia.Infrastructure.Persistence
{
    /// <summary>
    /// Contexto de la base de datos para la aplicación.
    /// Actúa como el puente principal con Entity Framework Core.
    /// </summary>
    public class AppDbContext : DbContext
    {
        /// <summary>
        /// Constructor requerido por EF Core para la inyección de dependencias.
        /// Recibe las opciones de configuración (como la cadena de conexión)
        /// desde el proyecto de API (Program.cs).
        /// </summary>
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Define el DbSet (la tabla) para la entidad Cliente.
        /// EF Core creará una tabla llamada "Clientes" basada en esto.
        /// </summary>
        public DbSet<Cliente> Clientes { get; set; }
    }
}