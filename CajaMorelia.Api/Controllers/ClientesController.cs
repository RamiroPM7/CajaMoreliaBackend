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
            try
            {
                // 1. Llama al caso de uso en la capa de Aplicación
                var clienteCreado = await _clienteService.CreateClienteAsync(request);

                // 2. Si es exitoso, devuelve HTTP 201 Created
                return CreatedAtAction(nameof(GetClienteById), new { id = clienteCreado.Id }, clienteCreado);
            }
            catch (Exception ex)
            {
                // 3. Manejo de Errores de Negocio (Duplicado)
                if (ex.Message.Contains("El correo electrónico ya está registrado"))
                {
                    // Un conflicto de datos (duplicado) debe devolver 409 Conflict o 400 Bad Request.
                    // Usaremos 400 ya que es un error en los datos de la petición.
                    return BadRequest(new { error = ex.Message });
                }

                // Si es cualquier otro error (ej. base de datos), devolvemos 500
                return StatusCode(500, new { error = "Error interno al procesar la solicitud." });
            }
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
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCliente(int id, [FromBody] ActualizarClienteRequest request)
        {
            try
            {
                // Llama al caso de uso en la capa de Aplicación
                await _clienteService.UpdateClienteAsync(id, request);

                // Devuelve HTTP 204 (No Content) si es exitoso
                return NoContent();
            }
            catch (Exception ex)
            {
                // 1. Manejo de error de Recurso No Encontrado
                if (ex.Message.Contains($"Cliente con ID {id} no encontrado"))
                {
                    return NotFound(new { error = ex.Message }); // 404 Not Found
                }

                // 2. Manejo de error de Regla de Negocio (Duplicado)
                if (ex.Message.Contains("El nuevo correo electrónico ya está registrado"))
                {
                    // Devuelve 400 Bad Request con solo el mensaje
                    return BadRequest(new { error = ex.Message });
                }

                // 3. Manejo de errores internos no esperados
                return StatusCode(500, new { error = "Error interno no especificado." });
            }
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