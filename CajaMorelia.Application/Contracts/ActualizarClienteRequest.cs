using System.ComponentModel.DataAnnotations;

namespace CajaMorelia.Application.Contracts
{
    /// <summary>
    /// DTO (Data Transfer Object) que define el contrato de entrada
    /// para el caso de uso "Actualizar Cliente".
    /// </summary>
    public class ActualizarClienteRequest
    {
        // Nota: El Id vendrá de la URL, no del cuerpo (body)
        [Required]
        public string Nombre { get; set; }
        [Required]
        [EmailAddress]
        public string Correo { get; set; }
        [Required]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "El teléfono debe contener exactamente 10 dígitos numéricos.")]
        public string Telefono { get; set; }
    }
}