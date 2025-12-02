using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PontosDeColeta.Services;
using PontosDeColeta.ViewModels;

namespace PontosDeColeta.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PontoColetaController : ControllerBase
    {
        private readonly IPontoColetaService _service;

        private readonly IMapper _mapper;
        public PontoColetaController(IPontoColetaService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize(Roles ="User, Admin")]
        public async Task<IActionResult> ObterTodos([FromQuery]int page = 1,[FromQuery] int pageSize = 10)
        {
            var pontosDeColeta = await _service.ObterTodosAsync(page, pageSize);
            return Ok(pontosDeColeta);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var pontoDeColeta = await _service.ObterPorIdAsync(id);
            if (pontoDeColeta == null)
            {
                return NotFound();
            }
            return Ok(pontoDeColeta);
        }

        [HttpPost]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> Adicionar([FromBody] PontoColetaCreateVm viewModel)
        {
            var criado =  await _service.AdicionarAsync(viewModel);
            var retorno = _mapper.Map<PontoColetaReadVm>(criado);
            return CreatedAtAction(nameof(ObterPorId), new { id = retorno.Id }, retorno);
        }

        [HttpPut("{id}")]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] PontoColetaUpdateVm viewModel)
        {
            var existente = await _service.ObterPorIdAsync(id);

            if (existente == null)
            {
                return NotFound();
            }
            await _service.AtualizarAsync(viewModel);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> Remover(int id)
        {
            var existente = await _service.ObterPorIdAsync(id);
            if (existente == null)
            {
                return NotFound();
            }
            await _service.RemoverAsync(id);
            return NoContent();
        }

       
    }
}
