using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaDeportivo.Models
{
    [Table("actividad")]
    public class Actividad
    {
        [Key]
        [Column("id_actividad")]
        public int IdActividad { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Column("descripcion")]
        public string? Descripcion { get; set; }

        [Required]
        [Column("horario_inicio", TypeName = "timestamp without time zone")]
        public DateTime HorarioInicio { get; set; }

        [Required]
        [Column("horario_fin", TypeName = "timestamp without time zone")]
        public DateTime HorarioFin { get; set; }

        [Required]
        [Column("cupo_maximo")]
        public int CupoMaximo { get; set; }

        [Required]
        [Column("cupo_disponible")]
        public int CupoDisponible { get; set; }

        [Required]
        [Column("id_entrenador")]
        public int IdEntrenador { get; set; }

        // Relaciones
        [ForeignKey(nameof(IdEntrenador))]
        public virtual Usuario Entrenador { get; set; } = null!;

        public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}