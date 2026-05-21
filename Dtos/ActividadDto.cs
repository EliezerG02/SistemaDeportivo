using System.ComponentModel.DataAnnotations;

namespace SistemaDeportivo.Dtos
{
    public class ActividadDto
    {
        public int IdActividad { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public DateTime HorarioInicio { get; set; }
        public DateTime HorarioFin { get; set; }
        public int CupoMaximo { get; set; }
        public int CupoDisponible { get; set; }
        public int IdEntrenador { get; set; }
        public string? EntrenadorNombre { get; set; }
    }

    public class CrearActividadDto
    {
        [Required]
        [MaxLength(255)]
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        [Required]
        public DateTime HorarioInicio { get; set; }
        [Required]
        public DateTime HorarioFin { get; set; }
        [Range(1, int.MaxValue)]
        public int CupoMaximo { get; set; }
        [Required]
        public int IdEntrenador { get; set; }
    }

    public class ActualizarActividadDto : CrearActividadDto
    {
        public int? CupoDisponible { get; set; }
    }

    public class InscritoDto
    {
        public int IdReserva { get; set; }
        public int IdUsuario { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public bool Asistencia { get; set; }
        public string Estado { get; set; } = string.Empty;
    }
}
