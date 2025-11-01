namespace CajaMorelia.Api.Middleware
{
    /// <summary>
    /// Middleware para interceptar todas las peticiones y validar la API Key.
    /// Si la clave es inválida o no existe, devuelve HTTP 401 Unauthorized.
    /// </summary>
    public class ApiKeyMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration; // Para leer appsettings.json
        private const string APIKEYNAME = "X-Api-Key";

        public ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _configuration = configuration; // ⬅️ Inyectamos la configuración
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // 1. Verificar si la cabecera "X-Api-Key" existe.
            if (!context.Request.Headers.TryGetValue(APIKEYNAME, out var extractedApiKey))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("API Key requerida. Acceso no autorizado.");
                return;
            }

            // 2. Obtener la clave secreta de la configuración (appsettings.json)
            var requiredApiKey = _configuration.GetValue<string>("ApiSettings:ApiKey");

            // 3. Comparar las claves
            if (!requiredApiKey.Equals(extractedApiKey))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("API Key inválida. Acceso no autorizado.");
                return;
            }

            await _next(context); // 4. Si la validación es exitosa, continúa al siguiente middleware/controlador
        }
    }
}