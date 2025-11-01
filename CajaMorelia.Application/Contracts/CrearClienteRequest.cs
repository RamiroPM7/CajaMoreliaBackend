using System;
using System.Collections.Generic;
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
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
    }
}
