using Xunit;
using Moq; // Para simular (mockear) dependencias
using CajaMorelia.Domain;
using CajaMorelia.Application.Contracts;
using CajaMorelia.Application.Services;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace CajaMorelia.Tests.ApplicationTests
{
    // Clase que contiene las pruebas unitarias para ClienteService
    public class ClienteServiceTests
    {
        // El objeto Moq se usa para simular el comportamiento de IClienteRepository
        private readonly Mock<IClienteRepository> _mockRepo;
        private readonly ClienteService _clienteService;

        public ClienteServiceTests()
        {
            // Se inicializa el mock y el servicio para cada prueba (Arrange inicial)
            _mockRepo = new Mock<IClienteRepository>();
            _clienteService = new ClienteService(_mockRepo.Object);
        }

        // ----------------------------------------------------------------------
        // PRUEBAS DE CREACIÓN (POST)
        // ----------------------------------------------------------------------

        [Fact]
        public async Task CreateClienteAsync_ShouldCallCreate_WhenEmailIsUnique()
        {
            // ARRANGE
            var request = new CrearClienteRequest
            { Nombre = "Test OK", Correo = "unique@ok.com", Telefono = "1234567890" };

            // Instruir al mock: ExistsByEmailAsync debe devolver FALSE (es único)
            _mockRepo.Setup(repo => repo.ExistsByEmailAsync(It.IsAny<string>()))
                     .ReturnsAsync(false);

            // Instruir al mock: CreateAsync debe devolver la entidad simulada
            _mockRepo.Setup(repo => repo.CreateAsync(It.IsAny<Cliente>()))
                     .ReturnsAsync(new Cliente { Id = 1 });

            // ACT
            await _clienteService.CreateClienteAsync(request);

            // ASSERT
            // Verificamos que el repositorio FUE llamado para crear la entidad UNA SOLA VEZ
            _mockRepo.Verify(repo => repo.CreateAsync(It.IsAny<Cliente>()), Times.Once());
        }

        [Fact]
        public async Task CreateClienteAsync_ShouldThrowException_WhenEmailExists()
        {
            // ARRANGE
            var request = new CrearClienteRequest
            { Nombre = "Test Fail", Correo = "duplicate@email.com", Telefono = "1234567890" };

            // Instruir al mock: ExistsByEmailAsync debe devolver TRUE (simulando que el correo ya está en la DB)
            _mockRepo.Setup(repo => repo.ExistsByEmailAsync(It.IsAny<string>()))
                     .ReturnsAsync(true);

            // ACT & ASSERT
            // Afirmamos que al ejecutar el servicio, DEBE lanzar una Excepción
            var exception = await Assert.ThrowsAsync<Exception>(() =>
                _clienteService.CreateClienteAsync(request));

            // Verificamos que el mensaje de error de negocio sea el correcto
            Assert.Contains("ya está registrado", exception.Message);

            // Verificamos que NUNCA intentó guardar
            _mockRepo.Verify(repo => repo.CreateAsync(It.IsAny<Cliente>()), Times.Never());
        }

        // ----------------------------------------------------------------------
        // PRUEBAS DE ACTUALIZACIÓN (PUT)
        // ----------------------------------------------------------------------

        [Fact]
        public async Task UpdateClienteAsync_ShouldThrowException_WhenClientNotFound()
        {
            // ARRANGE
            var request = new ActualizarClienteRequest
            { Correo = "a@b.com", Nombre = "Actualizar", Telefono = "1234567890" };
            const int nonExistentId = 99;

            // Instruir al mock: GetByIdAsync debe devolver NULL (no encontrado)
            _mockRepo.Setup(repo => repo.GetByIdAsync(nonExistentId))
                     .ReturnsAsync((Cliente)null);

            // ACT & ASSERT
            // Afirmamos que el servicio debe lanzar la excepción 'Cliente no encontrado'
            var exception = await Assert.ThrowsAsync<Exception>(() =>
                _clienteService.UpdateClienteAsync(nonExistentId, request));

            Assert.Contains($"Cliente con ID {nonExistentId} no encontrado.", exception.Message);
        }

        [Fact]
        public async Task UpdateClienteAsync_ShouldThrowException_WhenNewEmailIsTaken()
        {
            // ARRANGE
            const int clientId = 1;
            var existingClient = new Cliente { Id = clientId, Correo = "old@email.com", Nombre = "Existing", Telefono = "1111111111" };
            var updateRequest = new ActualizarClienteRequest { Correo = "taken@email.com" };

            // 1. Simular: Encontrar el cliente a actualizar
            _mockRepo.Setup(repo => repo.GetByIdAsync(clientId))
                     .ReturnsAsync(existingClient);

            // 2. Simular: El nuevo email YA EXISTE en otro lado
            _mockRepo.Setup(repo => repo.ExistsByEmailAsync(updateRequest.Correo))
                     .ReturnsAsync(true);

            // ACT & ASSERT
            var exception = await Assert.ThrowsAsync<Exception>(() =>
                _clienteService.UpdateClienteAsync(clientId, updateRequest));

            Assert.Contains("El nuevo correo electrónico ya está registrado por otro cliente.", exception.Message);

            // Verificamos que el método UpdateAsync NUNCA fue llamado
            _mockRepo.Verify(repo => repo.UpdateAsync(It.IsAny<Cliente>()), Times.Never());
        }

        // ----------------------------------------------------------------------
        // PRUEBAS DE ELIMINACIÓN (DELETE)
        // ----------------------------------------------------------------------

        [Fact]
        public async Task DeleteClienteAsync_ShouldCallDelete_WhenClientExists()
        {
            // ARRANGE
            const int clientId = 1;

            // 1. Simular: Encontrar el cliente
            _mockRepo.Setup(repo => repo.GetByIdAsync(clientId))
                     .ReturnsAsync(new Cliente { Id = clientId });

            // ACT
            await _clienteService.DeleteClienteAsync(clientId);

            // ASSERT
            // Verificamos que el repositorio FUE llamado para eliminar UNA SOLA VEZ
            _mockRepo.Verify(repo => repo.DeleteAsync(clientId), Times.Once());
        }
    }
}