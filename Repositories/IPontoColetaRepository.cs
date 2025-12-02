using PontosDeColeta.Model;

namespace PontosDeColeta.Repositories
{
    public interface IPontoColetaRepository
    {
        Task<IEnumerable<PontoColeta>> ObterTodosAsync(int page, int pageSize);
        Task<PontoColeta?> ObterPorIdAsync(int id);
        Task AdicionarAsync(PontoColeta pontoColeta);
        Task AtualizarAsync(PontoColeta pontoColeta);
        Task RemoverAsync(int id);
    }
}
