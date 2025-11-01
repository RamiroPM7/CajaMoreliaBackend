using CajaMorelia.Application.Contracts; // Para el DTO (CrearClienteRequest)
using CajaMorelia.Application.Services; // Para la interfaz (IClienteService)
using CajaMorelia.Domain; // Para la entidad Cliente
using Microsoft.AspNetCore.Mvc;

namespace CajaMorelia.Api.Controllers
{
    /// <summary>
    /// Adaptador de Entrada (API Controller).
    /// Recibe peticiones HTTP y las dirige a la capa de Aplicación.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")] // La URL será /api/clientes
    public class ClientesController : ControllerBase
    {
        private readonly IClienteService _clienteService;

        /// <summary>
        /// Constructor para inyectar el servicio de aplicación.
        /// </summary>
        public ClientesController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        /// <summary>
        /// Endpoint para crear un nuevo cliente.
        /// Responde a: POST /api/clientes
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateCliente([FromBody] CrearClienteRequest request)
        { 

            // Llama al caso de uso en la capa de Aplicación
            var clienteCreado = await _clienteService.CreateClienteAsync(request);

            // Ahora podemos usar CreatedAtAction, pero necesitamos un endpoint "GetById"
            // Por ahora, devolvemos Ok(clienteCreado), que es más simple y funciona.
            return Ok(clienteCreado);
        }

        /// <summary>
        /// Endpoint para obtener todos los clientes.
        /// Responde a: GET /api/clientes
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllClientes()
        {
            var clientes = await _clienteService.GetAllClientesAsync();
            return Ok(clientes);
        }

        /// <summary>
        /// Endpoint para obtener un cliente por su ID.
        /// Responde a: GET /api/clientes/5
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetClienteById(int id)
        {
            var cliente = await _clienteService.GetClienteByIdAsync(id);

            if (cliente == null)
            {
                // Si no se encuentra, devuelve un HTTP 404 (Not Found)
                return NotFound();
            }

            // Si se encuentra, devuelve un HTTP 200 (OK) con el cliente
            return Ok(cliente);
        }


        /// <summary>
        /// Endpoint para actualizar un cliente existente.
        /// Responde a: PUT /api/clientes/5
        /// </summary>
        /// <param name="id">El ID del cliente a actualizar (de la URL)</param>
        /// <param name="request">Los nuevos datos (del body)</param>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCliente(int id, [FromBody] ActualizarClienteRequest request)
        {
            // (Opcional pero recomendado) Verificar si el cliente existe primero
            var clienteExistente = await _clienteService.GetClienteByIdAsync(id);
            if (clienteExistente == null)
            {
                return NotFound(); // Devuelve 404 si no se encuentra
            }

            // Llama al caso de uso en la capa de Aplicación
            await _clienteService.UpdateClienteAsync(id, request);

            // Devuelve HTTP 204 (No Content), la respuesta estándar
            // para un PUT/PATCH exitoso que no devuelve datos.
            return NoContent();
        }


        /// <summary>
        /// Endpoint para eliminar un cliente por su ID.
        /// Responde a: DELETE /api/clientes/5
        /// </summary>
        /// <param name="id">El ID del cliente a eliminar.</param>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCliente(int id)
        {
            // Opcional: Verificamos si existe antes de intentar eliminar.
            // Si el cliente no existe, devolvemos 404.
            var clienteExistente = await _clienteService.GetClienteByIdAsync(id);
            if (clienteExistente == null)
            {
                return NotFound();
            }

            // Llamamos al caso de uso de eliminación
            await _clienteService.DeleteClienteAsync(id);

            // Devuelve HTTP 204 (No Content), la respuesta estándar para
            // una eliminación exitosa que no devuelve datos.
            return NoContent();
        }




    }
}