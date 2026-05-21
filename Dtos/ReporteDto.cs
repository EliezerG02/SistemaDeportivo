using System.ComponentModel.DataAnnotations;

namespace SistemaDeportivo.Dtos
{
    public class GenerarReporteDto
    {
        [Required]
        public DateTime FechaInicio { get; set; }
        [Required]
        public DateTime FechaFin { get; set; }
        [Required]
        public string Tipo { get; set; } = "AsistenciaPorActividad";
    }

    public class ReporteActividadDto
    {
        public int IdActividad { get; set; }
        public string Actividad { get; set; } = string.Empty;
        public int CuposOcupados { get; set; }
        public int AsistenciaReal { get; set; }
        public decimal PorcentajeAsistencia { get; set; }
    }

    public class ReporteUsoClienteDto
    {
        public int IdUsuario { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public int TotalReservas { get; set; }
        public int Asistencias { get; set; }
    }

    public class ReporteGeneradoDto
    {
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public IEnumerable<ReporteActividadDto> AsistenciaPorActividad { get; set; } = [];
        public IEnumerable<ReporteUsoClienteDto> UsoPorCliente { get; set; } = [];
        public IEnumerable<ReporteActividadDto> TopActividades { get; set; } = [];
    }
}
