# Prueba Técnica: Programador FULL STACK (Ejercicio 2 - Backend)

Solución a la evaluación para **Caja Morelia Valladolid**.

Este proyecto implementa una **API RESTful para la gestión de clientes** siguiendo la **Arquitectura Hexagonal (Puertos y Adaptadores)**, la cual es el estándar de diseño de software para Caja Morelia.

## 🚀 Arquitectura de la Solución (Proceso de Desarrollo)

La Arquitectura Hexagonal se eligió para garantizar el **desacoplamiento total** de la lógica de negocio (Dominio y Aplicación) de las tecnologías externas (Base de Datos, Framework API, etc.).

La solución se divide en cuatro proyectos, con dependencias unidireccionales (las flechas indican las dependencias):

| Proyecto | Capa Hexagonal | Responsabilidad | Dependencias |
| :--- | :--- | :--- | :--- |
| **`CajaMorelia.Domain`** | **Dominio (Núcleo)** | Define la entidad **Cliente** y el **Puerto** (`IClienteRepository`). Es la capa de reglas y contratos. | Ninguna |
| **`CajaMorelia.Application`** | **Aplicación (Casos de Uso)** | Contiene la lógica de negocio y los servicios (`IClienteService`). Orquesta las operaciones CRUD. | `Domain` |
| **`CajaMorelia.Infrastructure`** | **Infraestructura (Adaptador de Salida)** | Contiene la implementación del repositorio (`ClienteRepository`) usando **Entity Framework Core**. Implementa el Puerto del Dominio. | `Domain` |
| **`CajaMorelia.Api`** | **Adaptador de Entrada (API REST)** | Punto de entrada (Controladores) y el **Middleware de Seguridad**. Se encarga de la Inyección de Dependencias. | `Application`, `Infrastructure` |

### Flujo de Información (Creación de Cliente)

El flujo garantiza que la lógica de negocio no se contamine con EF Core o ASP.NET:

1.  **`ClientesController` (API):** Recibe el `POST` y el DTO (`CrearClienteRequest`).
2.  **API llama a:** `IClienteService.CreateClienteAsync()`.
3.  **`ClienteService` (Aplicación):** Convierte el DTO en una entidad de Dominio (`Cliente`).
4.  **Servicio llama a:** `IClienteRepository.CreateAsync()`.
5.  **`ClienteRepository` (Infraestructura):** Utiliza el `AppDbContext` de EF Core para ejecutar el `INSERT` en la base de datos SQL.
6.  **Respuesta:** El objeto `Cliente` regresa del Dominio a la API y se devuelve un `HTTP 201 Created` al cliente.

-----

## 🔒 Funcionalidad y Seguridad Implementada

### 1\. Endpoints CRUD Completos

| Método | Endpoint | Descripción | Resultado REST |
| :--- | :--- | :--- | :--- |
| **POST** | `/api/Clientes` | Crea un nuevo cliente. | `201 Created` |
| **GET** | `/api/Clientes` | Lista todos los clientes. | `200 OK` |
| **GET** | `/api/Clientes/{id}` | Obtiene un cliente específico. | `200 OK` o `404 Not Found` |
| **PUT** | `/api/Clientes/{id}` | Actualiza completamente un cliente existente. | `204 No Content` o `404 Not Found` |
| **DELETE** | `/api/Clientes/{id}` | Elimina un cliente. | `204 No Content` o `404 Not Found` |

### 2\. Middleware de Seguridad (API KEY)

Se implementó el requisito de seguridad mediante un **`ApiKeyMiddleware.cs`** registrado en el *pipeline* de `Program.cs`.

  * **Clave:** La clave secreta se lee desde `ApiSettings:ApiKey` en `appsettings.json` (`CMV_API_SECRET_2025`).
  * **Validación:** El Middleware verifica la cabecera **`X-Api-Key`** en **cada petición**.
  * **Respuesta:** Si la clave es incorrecta o falta, la API responde con **`HTTP 401 Unauthorized`**, deteniendo la ejecución del código del controlador.

-----

## 🛠️ Instrucciones de Configuración y Ejecución

### 1\. Prerrequisitos

  * [.NET SDK](https://dotnet.microsoft.com/download) (versión 8.0 o superior).
  * Una instancia de **SQL Server** accesible (utilizada por la cadena de conexión).

### 2\. Configuración de la Base de Datos

El proyecto usa Entity Framework Core con la siguiente cadena de conexión (definida en `CajaMorelia.Api/appsettings.json`):

```json
"DefaultConnection": "Server=VICTUS;Database=CajaMoreliaDb;Trusted_Connection=True;TrustServerCertificate=True"
```

La cadena de conexión predeterminada (`DefaultConnection`) en el archivo **`CajaMorelia.Api/appsettings.json`** está configurada para el entorno local de desarrollo (`Server=VICTUS`). Antes de ejecutar la API en cualquier otro entorno, este valor debe ser **actualizado** para apuntar correctamente a la instancia de SQL Server de destino y garantizar que la aplicación pueda acceder a la base de datos `CajaMoreliaDb`.

La base de datos se crea mediante migraciones:

1.  **Abrir la Consola:** En Visual Studio, ve a **Ver** \> **Otras ventanas** \> **Consola del Administrador de paquetes** (Package Manager Console).
2.  **Establecer Proyectos:**
      * Asegúrate de que el **Proyecto predeterminado** sea `CajaMorelia.Infrastructure`.
      * Asegúrate de que `CajaMorelia.Api` esté en **negrita** (Proyecto de inicio).
3.  **Aplicar la Migración:** Ejecuta el siguiente comando para crear la base de datos y la tabla `Clientes`:
    ```powershell
    Update-Database
    ```

### 3\. Ejecución de la API

1.  Asegúrate de que `CajaMorelia.Api` esté en negrita (Proyecto de inicio).
2.  Presiona **F5** o haz clic en el botón de "Ejecutar" en Visual Studio.

La funcionalidad se verificó rigurosamente utilizando Postman. Se utilizó esta herramienta (y no la interfaz predeterminada de Swagger, que no expone campos para cabeceras personalizadas) para asegurar el cumplimiento del requisito de seguridad.

X-Api-Key CMV_API_SECRET_2025

https://localhost:7196/api/Clientes

{
    "id": ,
    "nombre": "",
    "correo": "",
    "telefono": ""
}
