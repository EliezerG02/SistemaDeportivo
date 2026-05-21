using SistemaDeportivo.Models;

namespace SistemaDeportivo.Patterns.Factory
{
    public class UsuarioFactory : IUsuarioFactory
    {
        public Usuario CrearCliente(string nombre, string correo, string password, string? telefono) =>
            CrearUsuario(nombre, correo, password, telefono, "Cliente");

        public Usuario CrearEntrenador(string nombre, string correo, string password, string? telefono) =>
            CrearUsuario(nombre, correo, password, telefono, "Entrenador");

        public Usuario CrearAdministrador(string nombre, string correo, string password, string? telefono) =>
            CrearUsuario(nombre, correo, password, telefono, "Admin");

        private static Usuario CrearUsuario(string nombre, string correo, string password, string? telefono, string rol)
        {
            return new Usuario
            {
                Nombre = nombre,
                Correo = correo,
                Password = BCrypt.Net.BCrypt.HashPassword(password),
                Telefono = telefono,
                Rol = rol
            };
        }
    }
}
