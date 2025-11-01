using CajaMorelia.Application.Contracts; // Necesario para usar nuestro DTO
using CajaMorelia.Domain; // Necesario para usar la entidad Cliente

namespace CajaMorelia.Application.Services
{
    /// <summary>
    /// Interfaz para el Caso de Uso (Servicio de Aplicación).
    /// Define las operaciones de negocio que la API puede invocar.
    /// </summary>
    public interface IClienteService
    {
        /// <summary>
        /// Caso de uso para crear un nuevo cliente.
        /// Recibe el DTO de la API y devuelve la entidad Cliente creada.
        /// </summary>
        Task<Cliente> CreateClienteAsync(CrearClienteRequest request);

        /// <summary>
        /// Caso de uso para obtener un cliente por su ID.
        /// </summary>
        Task<Cliente> GetClienteByIdAsync(int id);

        /// <summary>
        /// Caso de uso para obtener todos los clientes.
        /// </summary>
        Task<IReadOnlyList<Cliente>> GetAllClientesAsync();



        /// <summary>
        /// Caso de uso para actualizar un cliente existente.
        /// </summary>
        /// <param name="id">El ID del cliente a actualizar (de la URL)</param>
        /// <param name="request">Los nuevos datos (del body)</param>
        Task UpdateClienteAsync(int id, ActualizarClienteRequest request);


        /// <summary>
        /// Caso de uso para eliminar un cliente por su ID.
        /// </summary>
        /// <param name="id">El ID del cliente a eliminar.</param>
        Task DeleteClienteAsync(int id);

    }
}