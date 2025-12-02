using PontosDeColeta.Model;
using PontosDeColeta.Repositories;
using PontosDeColeta.ViewModels;

namespace PontosDeColeta.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repository;
        public UsuarioService(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        public async Task CadastrarUsuarioAsync(UsuarioVm viewModel)
        {
            var existente = await _repository.BuscarPorEmailAsync(viewModel.Email);

            if (existente != null)
                throw new Exception("Email já cadastrado");

            string senhaHash = BCrypt.Net.BCrypt.HashPassword(viewModel.Senha);
            var usuario = new Usuario
            {
                Nome = viewModel.Nome,
                Email = viewModel.Email,
                SenhaHash = senhaHash,
                Role = viewModel.Role
            };
            await _repository.CadastrarAsync(usuario);

        }


        public async Task<Usuario?> ValidarLoginAsync(string email, string senha)
        {
            var usuario = await _repository.BuscarPorEmailAsync(email);
            if (usuario == null)
            {
                return null;
            }

            bool senhaValida = BCrypt.Net.BCrypt.Verify(senha, usuario.SenhaHash);
            return senhaValida ? usuario : null;
           
        }
    }
}
