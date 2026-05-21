using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaDeportivo.Models
{
    [Table("notificacion")]
    public class Notificacion
    {
        [Key]
        [Column("id_notificacion")]
        public int IdNotificacion { get; set; }

        [Required]
        [Column("mensaje")]
        public string Mensaje { get; set; } = string.Empty;

        [Required]
        [Column("fecha_envio", TypeName = "timestamp without time zone")]
        public DateTime FechaEnvio { get; set; }

        [Required]
        [Column("leido")]
        public bool Leido { get; set; }

        [Required]
        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        // Relaciones
        [ForeignKey(nameof(IdUsuario))]
        public virtual Usuario Usuario { get; set; } = null!;
    }
}