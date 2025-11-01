using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CajaMorelia.Domain
{
    /// <summary>
    /// Interfaz (Puerto) que define las operaciones de persistencia
    /// para la entidad Cliente.
    /// El Dominio define este contrato, y la Infraestructura lo implementa.
    /// </summary>
    public interface IClienteRepository
    {
        Task<Cliente> GetByIdAsync(int id);
        Task<IReadOnlyList<Cliente>> GetAllAsync();
        Task<Cliente> CreateAsync(Cliente cliente);
        Task UpdateAsync(Cliente cliente);
        Task DeleteAsync(int id);
        /// <summary>
        /// Determina si un cliente con el correo electrónico dado ya existe.
        /// </summary>
        Task<bool> ExistsByEmailAsync(string email);
    }
}
