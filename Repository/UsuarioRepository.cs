using Microsoft.EntityFrameworkCore;
using SistemaDeportivo.Data;
using SistemaDeportivo.IRepository;
using SistemaDeportivo.Models;

namespace SistemaDeportivo.Repository
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly ApplicationDbContext _context;

        public UsuarioRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario?> ObtenerPorIdAsync(int id) =>
            await _context.Usuarios.FindAsync(id);

        public async Task<Usuario?> ObtenerPorCorreoAsync(string correo) =>
            await _context.Usuarios.FirstOrDefaultAsync(u => u.Correo.ToLower() == correo.ToLower());

        public async Task<IEnumerable<Usuario>> ObtenerEntrenadoresAsync() =>
            await _context.Usuarios
                .Where(u => u.Rol == "Entrenador")
                .OrderBy(u => u.Nombre)
                .ToListAsync();

        public async Task<Usuario> CrearAsync(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
            return usuario;
        }

        public async Task<Usuario?> ActualizarAsync(int id, Usuario usuario)
        {
            var existente = await _context.Usuarios.FindAsync(id);
            if (existente is null) return null;

            existente.Nombre = usuario.Nombre;
            existente.Correo = usuario.Correo;
            existente.Telefono = usuario.Telefono;
            existente.Rol = usuario.Rol;

            await _context.SaveChangesAsync();
            return existente;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario is null) return false;

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExisteCorreoAsync(string correo, int? excluirId = null) =>
            await _context.Usuarios.AnyAsync(u =>
                u.Correo.ToLower() == correo.ToLower() &&
                (!excluirId.HasValue || u.IdUsuario != excluirId.Value));
    }
}
