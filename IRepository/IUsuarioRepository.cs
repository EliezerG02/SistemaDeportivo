using SistemaDeportivo.Models;

namespace SistemaDeportivo.IRepository
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> ObtenerPorIdAsync(int id);
        Task<Usuario?> ObtenerPorCorreoAsync(string correo);
        Task<IEnumerable<Usuario>> ObtenerEntrenadoresAsync();
        Task<Usuario> CrearAsync(Usuario usuario);
        Task<Usuario?> ActualizarAsync(int id, Usuario usuario);
        Task<bool> EliminarAsync(int id);
        Task<bool> ExisteCorreoAsync(string correo, int? excluirId = null);
    }
}
