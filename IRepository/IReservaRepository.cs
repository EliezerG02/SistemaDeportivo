using SistemaDeportivo.Models;

namespace SistemaDeportivo.IRepository
{
    public interface IReservaRepository
    {
        Task<Reserva?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Reserva>> ObtenerPorUsuarioAsync(int usuarioId);
        Task<(bool Ok, string Mensaje, Reserva? Reserva)> CrearAsync(int usuarioId, int actividadId);
        Task<(bool Ok, string Mensaje)> CancelarAsync(int reservaId, int usuarioId, bool esAdmin);
        Task<(bool Ok, string Mensaje, Reserva? Reserva)> MarcarAsistenciaAsync(int reservaId, bool asistencia);
    }
}
