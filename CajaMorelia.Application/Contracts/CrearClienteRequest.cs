using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CajaMorelia.Application.Contracts
{
    /// <summary>
    /// DTO (Data Transfer Object) que define el contrato de entrada
    /// para el caso de uso "Crear Cliente".
    /// </summary>
    public class CrearClienteRequest
    {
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
