using PontosDeColeta.Model;
using PontosDeColeta.ViewModels;

namespace PontosDeColeta.Services
{
    public interface IUsuarioService
    {
        public Task<Usuario?> ValidarLoginAsync(string email, string senha);

        public Task CadastrarUsuarioAsync(UsuarioVm viewModel);
    }
}
