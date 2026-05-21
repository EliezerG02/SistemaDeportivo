using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaDeportivo.Models
{
    [Table("reserva")]
    public class Reserva
    {
        [Key]
        [Column("id_reserva")]
        public int IdReserva { get; set; }

        [Required]
        [Column("fecha_reserva", TypeName = "timestamp without time zone")]
        public DateTime FechaReserva { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("estado")]
        public string Estado { get; set; } = string.Empty;

        [Required]
        [Column("asistencia")]
        public bool Asistencia { get; set; }

        [Required]
        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        [Required]
        [Column("id_actividad")]
        public int IdActividad { get; set; }

        // Relaciones
        [ForeignKey(nameof(IdUsuario))]
        public virtual Usuario Usuario { get; set; } = null!;

        [ForeignKey(nameof(IdActividad))]
        public virtual Actividad Actividad { get; set; } = null!;
    }
}