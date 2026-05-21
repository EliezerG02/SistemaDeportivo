using SistemaDeportivo.Models;

namespace SistemaDeportivo.Patterns.Factory
{
    public interface IUsuarioFactory
    {
        Usuario CrearCliente(string nombre, string correo, string password, string? telefono);
        Usuario CrearEntrenador(string nombre, string correo, string password, string? telefono);
        Usuario CrearAdministrador(string nombre, string correo, string password, string? telefono);
    }
}
