using System.ComponentModel.DataAnnotations;

namespace SistemaDeportivo.Dtos
{
    public class ReservaDto
    {
        public int IdReserva { get; set; }
        public DateTime FechaReserva { get; set; }
        public string Estado { get; set; } = string.Empty;
        public bool Asistencia { get; set; }
        public int IdUsuario { get; set; }
        public int IdActividad { get; set; }
        public string? ActividadNombre { get; set; }
        public DateTime? HorarioInicio { get; set; }
        public DateTime? HorarioFin { get; set; }
    }

    public class CrearReservaDto
    {
        [Required]
        public int IdActividad { get; set; }
        public int? IdUsuario { get; set; }
    }

    public class MarcarAsistenciaDto
    {
        [Required]
        public bool Asistencia { get; set; }
    }
}
