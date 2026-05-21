using Microsoft.EntityFrameworkCore;
using SistemaDeportivo.Data;
using SistemaDeportivo.IRepository;
using SistemaDeportivo.Models;
using SistemaDeportivo.Services;

namespace SistemaDeportivo.Repository
{
    public class ReservaRepository : IReservaRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ReservaRepository> _logger;
        private readonly IAuditoriaService _auditoria;

        public ReservaRepository(ApplicationDbContext context, ILogger<ReservaRepository> logger, IAuditoriaService auditoria)
        {
            _context = context;
            _logger = logger;
            _auditoria = auditoria;
        }

        public async Task<Reserva?> ObtenerPorIdAsync(int id) =>
            await _context.Reservas
                .Include(r => r.Actividad)
                .Include(r => r.Usuario)
                .FirstOrDefaultAsync(r => r.IdReserva == id);

        public async Task<IEnumerable<Reserva>> ObtenerPorUsuarioAsync(int usuarioId) =>
            await _context.Reservas
                .Include(r => r.Actividad)
                .Where(r => r.IdUsuario == usuarioId)
                .OrderByDescending(r => r.FechaReserva)
                .ToListAsync();

        public async Task<(bool Ok, string Mensaje, Reserva? Reserva)> CrearAsync(int usuarioId, int actividadId)
        {
            var actividad = await _context.Actividades.FindAsync(actividadId);
            if (actividad is null) return (false, "Actividad no encontrada.", null);
            if (actividad.CupoDisponible <= 0) return (false, "No hay cupo disponible.", null);

            var solapada = await _context.Reservas
                .Include(r => r.Actividad)
                .AnyAsync(r =>
                    r.IdUsuario == usuarioId &&
                    r.Estado == "Activa" &&
                    r.Actividad.HorarioInicio < actividad.HorarioFin &&
                    actividad.HorarioInicio < r.Actividad.HorarioFin);

            if (solapada) return (false, "Ya tienes una reserva en ese horario.", null);

            var reserva = new Reserva
            {
                IdUsuario = usuarioId,
                IdActividad = actividadId,
                FechaReserva = DateTime.Now,
                Estado = "Activa",
                Asistencia = false
            };

            actividad.CupoDisponible--;
            _context.Reservas.Add(reserva);
            _context.Notificaciones.Add(new Notificacion
            {
                IdUsuario = usuarioId,
                Mensaje = $"Reserva confirmada para {actividad.Nombre}.",
                FechaEnvio = DateTime.Now,
                Leido = false
            });

            await _context.SaveChangesAsync();
            _logger.LogInformation("Reserva creada: usuario {UsuarioId}, actividad {ActividadId}", usuarioId, actividadId);
            _auditoria.Registrar("Reserva creada", $"Usuario {usuarioId}, actividad {actividadId}, reserva {reserva.IdReserva}");
            return (true, "Reserva confirmada.", await ObtenerPorIdAsync(reserva.IdReserva));
        }

        public async Task<(bool Ok, string Mensaje)> CancelarAsync(int reservaId, int usuarioId, bool esAdmin)
        {
            var reserva = await _context.Reservas.Include(r => r.Actividad).FirstOrDefaultAsync(r => r.IdReserva == reservaId);
            if (reserva is null) return (false, "Reserva no encontrada.");
            if (!esAdmin && reserva.IdUsuario != usuarioId) return (false, "No puedes cancelar una reserva de otro usuario.");
            if (reserva.Estado != "Activa") return (false, "La reserva ya no esta activa.");
            if (reserva.Actividad.HorarioInicio <= DateTime.Now.AddHours(2)) return (false, "No se puede cancelar, faltan menos de 2 horas.");

            reserva.Estado = "Cancelada";
            reserva.Actividad.CupoDisponible++;
            _context.Notificaciones.Add(new Notificacion
            {
                IdUsuario = reserva.IdUsuario,
                Mensaje = $"Cancelacion exitosa para {reserva.Actividad.Nombre}.",
                FechaEnvio = DateTime.Now,
                Leido = false
            });

            await _context.SaveChangesAsync();
            _logger.LogInformation("Reserva cancelada: {ReservaId}", reservaId);
            _auditoria.Registrar("Reserva cancelada", $"Reserva {reservaId}, usuario {reserva.IdUsuario}");
            return (true, "Cancelacion exitosa.");
        }

        public async Task<(bool Ok, string Mensaje, Reserva? Reserva)> MarcarAsistenciaAsync(int reservaId, bool asistencia)
        {
            var reserva = await ObtenerPorIdAsync(reservaId);
            if (reserva is null) return (false, "Reserva no encontrada.", null);
            if (DateTime.Now > reserva.Actividad.HorarioFin.AddHours(1))
            {
                return (false, "Ya no se puede modificar la asistencia despues de 1 hora de finalizada la clase.", null);
            }

            reserva.Asistencia = asistencia;
            await _context.SaveChangesAsync();
            _auditoria.Registrar("Asistencia actualizada", $"Reserva {reservaId}, asistencia {asistencia}");
            return (true, "Asistencia actualizada.", reserva);
        }
    }
}
