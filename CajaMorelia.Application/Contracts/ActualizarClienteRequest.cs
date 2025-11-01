namespace CajaMorelia.Application.Contracts
{
    /// <summary>
    /// DTO (Data Transfer Object) que define el contrato de entrada
    /// para el caso de uso "Actualizar Cliente".
    /// </summary>
    public class ActualizarClienteRequest
    {
        // Nota: El Id vendrá de la URL, no del cuerpo (body)
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
    }
}