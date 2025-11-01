using CajaMorelia.Application.Contracts; // Para el DTO
using CajaMorelia.Application.Services; // Para la interfaz IClienteService
using CajaMorelia.Domain; // Para la entidad Cliente y la IClienteRepository

namespace CajaMorelia.Application.Services
{
    /// <summary>
    /// Implementación del Caso de Uso para Clientes.
    /// Orquesta la lógica de negocio.
    /// </summary>
    public class ClienteService : IClienteService
    {
        // El servicio DEPENDE de la interfaz del Dominio, no de la base de datos.
        private readonly IClienteRepository _clienteRepository;

        /// <summary>
        /// Constructor para Inyección de Dependencias.
        /// Recibe la implementación del repositorio (de Infrastructure)
        /// y la asigna a nuestra variable local.
        /// </summary>
        public ClienteService(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        /// <summary>
        /// Lógica para el caso de uso "Crear Cliente".
        /// </summary>
        public async Task<Cliente> CreateClienteAsync(CrearClienteRequest request)
        {
            // 1. Mapear/Convertir el DTO (contrato) a una Entidad de Dominio
            var nuevoCliente = new Cliente
            {
                Nombre = request.Nombre,
                Correo = request.Correo,
                Telefono = request.Telefono
            };

            // 2. Usar el repositorio para crear la entidad
            var clienteCreado = await _clienteRepository.CreateAsync(nuevoCliente);

            // 3. Devolver la entidad creada
            return clienteCreado;
        }

        /// <summary>
        /// Lógica para el caso de uso "Obtener Cliente por ID".
        /// Simplemente delega al repositorio.
        /// </summary>
        public async Task<Cliente> GetClienteByIdAsync(int id)
        {
            return await _clienteRepository.GetByIdAsync(id);
        }

        /// <summary>
        /// Lógica para el caso de uso "Obtener Todos los Clientes".
        /// Simplemente delega al repositorio.
        /// </summary>
        public async Task<IReadOnlyList<Cliente>> GetAllClientesAsync()
        {
            return await _clienteRepository.GetAllAsync();
        }


        /// <summary>
        /// Lógica para el caso de uso "Actualizar Cliente".
        /// </summary>
        public async Task UpdateClienteAsync(int id, ActualizarClienteRequest request)
        {
            // 1. Obtener la entidad existente de la base de datos
            var clienteExistente = await _clienteRepository.GetByIdAsync(id);

            // 2. Validar si el cliente existe
            if (clienteExistente == null)
            {
                // En un caso real, podríamos lanzar una excepción NotFound
                // Por ahora, simplemente no hacemos nada si no existe
                return;
            }

            // 3. Mapear/Actualizar las propiedades del DTO a la entidad
            clienteExistente.Nombre = request.Nombre;
            clienteExistente.Correo = request.Correo;
            clienteExistente.Telefono = request.Telefono;

            // 4. Usar el repositorio para persistir los cambios
            await _clienteRepository.UpdateAsync(clienteExistente);
        }

        /// <summary>
        /// Lógica para el caso de uso "Eliminar Cliente".
        /// </summary>
        /// <param name="id">El ID del cliente a eliminar.</param>
        public async Task DeleteClienteAsync(int id)
        {
            // 1. Obtener la entidad existente (opcional, pero buena práctica para validación)
            var clienteExistente = await _clienteRepository.GetByIdAsync(id);

            // 2. Validar si el cliente existe antes de eliminar
            if (clienteExistente == null)
            {
                // En un caso real con manejo de excepciones, lanzaríamos una NotFoundException.
                // Por ahora, simplemente retornamos si no existe.
                return;
            }

            // 3. Delegar la operación de eliminación al repositorio
            await _clienteRepository.DeleteAsync(id);
        }



    }
}