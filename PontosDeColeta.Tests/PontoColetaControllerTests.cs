using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Moq;
using PontosDeColeta.Controllers;
using PontosDeColeta.Services;
using PontosDeColeta.ViewModels;

namespace PontosDeColeta.Tests
{
    public class PontoColetaControllerTests
    {
        [Fact]
        public async Task ListarTodos_DeveRetornarStatus200()
        {
            //Arrange

            var mockService = new Mock<IPontoColetaService>();
            var mockMapper = new Mock<IMapper>();

            mockService.Setup(s => s.ObterTodosAsync(1,10))
            .ReturnsAsync(new List<PontoColetaListVm>());

            var controller = new PontoColetaController(mockService.Object, mockMapper.Object);

            //Act

            var resultado = await controller.ObterTodos(1,10);

            //Assert
            var okResult = Assert.IsType<OkObjectResult>(resultado);
            Assert.Equal(200, okResult.StatusCode);

        }
    }  
}
