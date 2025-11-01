using CajaMorelia.Domain; // Para IClienteRepository y Cliente
using CajaMorelia.Infrastructure.Persistence; // Para AppDbContext
using Microsoft.EntityFrameworkCore; // Para los métodos de EF Core

namespace CajaMorelia.Infrastructure.Repositories
{
    /// <summary>
    /// Implementación concreta (Adaptador) del repositorio de Clientes.
    /// Esta clase SÍ sabe cómo hablar con la base de datos (usando EF Core).
    /// </summary>
    public class ClienteRepository : IClienteRepository
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Constructor que inyecta el DbContext.
        /// </summary>
        public ClienteRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// (C) Crea un nuevo cliente en la base de datos.
        /// </summary>
        public async Task<Cliente> CreateAsync(Cliente cliente)
        {
            await _context.Clientes.AddAsync(cliente);
            await _context.SaveChangesAsync();
            return cliente;
        }

        /// <summary>
        /// (R) Obtiene todos los clientes.
        /// </summary>
        public async Task<IReadOnlyList<Cliente>> GetAllAsync()
        {
            return await _context.Clientes.ToListAsync();
        }

        /// <summary>
        /// (R) Obtiene un cliente por su ID.
        /// </summary>
        public async Task<Cliente> GetByIdAsync(int id)
        {
            // FindAsync es la forma optimizada de buscar por Clave Primaria
            return await _context.Clientes.FindAsync(id);
        }

        /// <summary>
        /// (U) Actualiza un cliente existente.
        /// </summary>
        public async Task UpdateAsync(Cliente cliente)
        {
            // Le decimos a EF Core que esta entidad ha sido modificada
            _context.Entry(cliente).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// (D) Elimina un cliente por su ID.
        /// </summary>
        public async Task DeleteAsync(int id)
        {
            var cliente = await GetByIdAsync(id);
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// (Validación) Verifica si ya existe un cliente con el correo dado.
        /// </summary>
        public async Task<bool> ExistsByEmailAsync(string email)
        {
            return await _context.Clientes
                .AnyAsync(c => c.Correo.ToLower() == email.ToLower());
        }
    }
}