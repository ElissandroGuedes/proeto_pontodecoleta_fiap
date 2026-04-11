using Microsoft.AspNetCore.Mvc;
using Moq;
using PontosDeColeta.Controllers;
using PontosDeColeta.Model;
using PontosDeColeta.Services;
using PontosDeColeta.ViewModels;

namespace PontosDeColeta.Tests
{
    public class UsuarioControllerTests
    {
        [Fact]

        public async Task Login_DeveRetornarStatus200()
        {
            //Arrange
            var mockService = new Mock<IUsuarioService>();

            mockService.Setup(service => service.ValidarLoginAsync("teste@exemplo.com","123456"))
                       .ReturnsAsync(new Usuario { Id = 1, Nome = "Teste", Email = "teste@exemplo",Role = "Admin" });

            var controller = new UsuarioController(mockService.Object);

            //Act
            var result = await controller.Login(new LoginVm { Email = "teste@exemplo.com", Senha = "123456" });

            //Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);


        }

    }
}
