using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaDeportivo.Models
{
    [Table("usuario")]
    public class Usuario
    {
        [Key]
        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        [Column("correo")]
        public string Correo { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        [Column("password")]
        public string Password { get; set; } = string.Empty;

        [MaxLength(50)]
        [Column("telefono")]
        public string? Telefono { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("rol")]
        public string Rol { get; set; } = string.Empty;

        // Propiedades de navegación (Relaciones)
        public virtual ICollection<Actividad> ActividadesComoEntrenador { get; set; } = new List<Actividad>();
        public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
        public virtual ICollection<Reporte> ReportesGenerados { get; set; } = new List<Reporte>();
        public virtual ICollection<Notificacion> Notificaciones { get; set; } = new List<Notificacion>();
    }
}