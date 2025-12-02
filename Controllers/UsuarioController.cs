using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PontosDeColeta.Model;
using PontosDeColeta.Services;
using PontosDeColeta.ViewModels;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PontosDeColeta.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {

        private readonly IUsuarioService _service;

        public UsuarioController(IUsuarioService service)
        {
            _service = service;
        }

        [HttpPost("cadastrar")]
        public async Task<IActionResult> Cadastrar([FromBody] UsuarioVm viewModel)
        {
            try
            {
                await _service.CadastrarUsuarioAsync(viewModel);
                return Created("api/usuario/cadastrar", new { Mensagem = "Usuário cadastrado com sucesso" });

            }
            catch (Exception ex)
            {
                return BadRequest(new { Erro = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginVm viewModel)
        {

            if (string.IsNullOrEmpty(viewModel.Email) || string.IsNullOrEmpty(viewModel.Senha))
            {
                return BadRequest(new { Erro = "Email e senha são obrigatórios" });
            }

            var usuario = await _service.ValidarLoginAsync(viewModel.Email, viewModel.Senha);

            if (usuario == null)
            {
                return Unauthorized(new { Erro = "Email ou senha inválidos" });
            }

            var token = GerarToken(usuario);

            return Ok(new { 
                Mensagem = "Login realizado com sucesso", 
                UsuarioId = usuario.Id,
                UsuarioNome = usuario.Nome,
                Role = usuario.Role,
                Token = token});
        }

        private string GerarToken(Usuario usuario)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes("q7zFf1kzYz9hV2p3s4u5w6x7y8z9a0b1c2d3e4f5g6h7i8j9k0l1m2n3o4p5q6r7s8t9u0v1w2x3y4z5a6b7c8d9e0f1g2h3i4j5k6l7m8n9o0p1q2r3s4t5u6v7w8x9y0z1a2b3c4d5e6f7g8h9i0j1k2l3m4n5o6p7q8r9s0t1u2v3w4x5y6z7a8b9c0d1e2f3g4h5i6j7k8l9m0n1o2p3q4r5s6t7u8v9w0x1y2z3a4b5c6d7e8f9g0h1i2j3k4l5m6n7o8p9q0r1s2t3u4v5w6x7y8z9");
            
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, usuario.Role),
                new Claim(ClaimTypes.Name, usuario.Nome)
            };

            var credenciais = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credenciais
            );

            return tokenHandler.WriteToken(token);


        }
    }
}


