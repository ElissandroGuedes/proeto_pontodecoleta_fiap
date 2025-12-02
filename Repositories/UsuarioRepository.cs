using Microsoft.EntityFrameworkCore;
using PontosDeColeta.Data.Contexts;
using PontosDeColeta.Model;

namespace PontosDeColeta.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly DatabaseContext _context;

        public UsuarioRepository(DatabaseContext context)
        {
            _context = context;
        }
        public async Task<Usuario?> BuscarPorEmailAsync(string email)
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task CadastrarAsync(Usuario usuario)
        {
            _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();
        }
    }
}
