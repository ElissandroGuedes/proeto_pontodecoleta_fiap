using PontosDeColeta.Model;

namespace PontosDeColeta.Repositories
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> BuscarPorEmailAsync(string email);
        Task CadastrarAsync(Usuario usuario);
    }
}
