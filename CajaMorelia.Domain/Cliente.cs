using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CajaMorelia.Domain
{
    /// <summary>
    /// Esta es la entidad principal (Agregado Raíz) de nuestro dominio.
    /// Representa al Cliente con sus propiedades de negocio.
    /// No tiene dependencias de Entity Framework ni de la API.
    /// </summary>
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
    }
}
