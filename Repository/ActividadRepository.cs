using Microsoft.EntityFrameworkCore;
using SistemaDeportivo.Data;
using SistemaDeportivo.IRepository;
using SistemaDeportivo.Models;

namespace SistemaDeportivo.Repository
{
    public class ActividadRepository : IActividadRepository
    {
        private readonly ApplicationDbContext _context;

        public ActividadRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Actividad>> ObtenerTodasAsync() =>
            await _context.Actividades
                .Include(a => a.Entrenador)
                .OrderBy(a => a.HorarioInicio)
                .ToListAsync();

        public async Task<Actividad?> ObtenerPorIdAsync(int id) =>
            await _context.Actividades
                .Include(a => a.Entrenador)
                .FirstOrDefaultAsync(a => a.IdActividad == id);

        public async Task<Actividad> CrearAsync(Actividad actividad)
        {
            actividad.CupoDisponible = actividad.CupoMaximo;
            _context.Actividades.Add(actividad);
            await _context.SaveChangesAsync();
            return actividad;
        }

        public async Task<Actividad?> ActualizarAsync(int id, Actividad actividad)
        {
            var existente = await _context.Actividades.FindAsync(id);
            if (existente is null) return null;

            existente.Nombre = actividad.Nombre;
            existente.Descripcion = actividad.Descripcion;
            existente.HorarioInicio = actividad.HorarioInicio;
            existente.HorarioFin = actividad.HorarioFin;
            existente.CupoMaximo = actividad.CupoMaximo;
            existente.CupoDisponible = actividad.CupoDisponible;
            existente.IdEntrenador = actividad.IdEntrenador;

            await _context.SaveChangesAsync();
            return await ObtenerPorIdAsync(id);
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var actividad = await _context.Actividades.FindAsync(id);
            if (actividad is null) return false;

            _context.Actividades.Remove(actividad);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Reserva>> ObtenerInscritosAsync(int actividadId) =>
            await _context.Reservas
                .Include(r => r.Usuario)
                .Where(r => r.IdActividad == actividadId && r.Estado == "Activa")
                .OrderBy(r => r.Usuario.Nombre)
                .ToListAsync();
    }
}
