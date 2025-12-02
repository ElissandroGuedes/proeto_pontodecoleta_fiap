using PontosDeColeta.Model;
using PontosDeColeta.ViewModels;

namespace PontosDeColeta.Services
{
    public interface IPontoColetaService
    {
        Task<IEnumerable<PontoColetaListVm>> ObterTodosAsync(int page, int pageSize);
        Task<PontoColetaDetalheVm?> ObterPorIdAsync(int id);
        Task<PontoColeta>AdicionarAsync(PontoColetaCreateVm viewModel);
        Task AtualizarAsync(PontoColetaUpdateVm viewModel);
        Task RemoverAsync(int id);
    }
}
