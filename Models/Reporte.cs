using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaDeportivo.Models
{
    [Table("reporte")]
    public class Reporte
    {
        [Key]
        [Column("id_reporte")]
        public int IdReporte { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("tipo")]
        public string Tipo { get; set; } = string.Empty;

        [Required]
        [Column("fecha_inicio", TypeName = "date")]
        public DateTime FechaInicio { get; set; }

        [Required]
        [Column("fecha_fin", TypeName = "date")]
        public DateTime FechaFin { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("formato")]
        public string Formato { get; set; } = string.Empty;

        [Required]
        [Column("id_admin")]
        public int IdAdmin { get; set; }

        // Relaciones
        [ForeignKey(nameof(IdAdmin))]
        public virtual Usuario Admin { get; set; } = null!;
    }
}