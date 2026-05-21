using SistemaDeportivo.Models;

namespace SistemaDeportivo.IRepository
{
    public interface IActividadRepository
    {
        Task<IEnumerable<Actividad>> ObtenerTodasAsync();
        Task<Actividad?> ObtenerPorIdAsync(int id);
        Task<Actividad> CrearAsync(Actividad actividad);
        Task<Actividad?> ActualizarAsync(int id, Actividad actividad);
        Task<bool> EliminarAsync(int id);
        Task<IEnumerable<Reserva>> ObtenerInscritosAsync(int actividadId);
    }
}
