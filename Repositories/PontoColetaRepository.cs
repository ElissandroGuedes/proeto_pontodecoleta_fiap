using Microsoft.EntityFrameworkCore;
using PontosDeColeta.Data.Contexts;
using PontosDeColeta.Model;

namespace PontosDeColeta.Repositories
{
    public class PontoColetaRepository : IPontoColetaRepository
    {

        private readonly DatabaseContext _context;

        public PontoColetaRepository(DatabaseContext context)
        {
            _context = context;
        }
        public async Task AdicionarAsync(PontoColeta pontoColeta)
        {
            _context.PontosDeColeta.Add(pontoColeta);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(PontoColeta pontoColeta)
        {
            _context.PontosDeColeta.Update(pontoColeta);
            await _context.SaveChangesAsync();
        }

        public async Task<PontoColeta?> ObterPorIdAsync(int id)
        {
            return await _context.PontosDeColeta.FindAsync(id);
        }

        public async Task<IEnumerable<PontoColeta>> ObterTodosAsync(int page, int pageSize)
        {
            return await _context.PontosDeColeta
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var pontoColeta = await ObterPorIdAsync(id);
            if (pontoColeta != null)
            {
                _context.PontosDeColeta.Remove(pontoColeta);
                await _context.SaveChangesAsync();
            }
        }
    }
}
