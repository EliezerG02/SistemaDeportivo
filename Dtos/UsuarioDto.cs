using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaDeportivo.Dtos
{
    public class UsuarioDto
    {
        public int IdUsuario { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        [Column("correo")]
        public string Correo { get; set; } = string.Empty;

        [MaxLength(255)]
        [Column("password")]
        public string? Password { get; set; }

        [MaxLength(50)]
        [Column("telefono")]
        public string? Telefono { get; set; }

        [MaxLength(50)]
        [Column("rol")]
        public string Rol { get; set; } = "Cliente";
    }
    public class CrearUsuarioDto
    {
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
    }
    public class ActualizarUsuarioDto
    {
        public int IdUsuario { get; set; }
        [Required]
        [MaxLength(255)]
        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;
        [Required]
        [MaxLength(255)]
        [Column("correo")]
        public string Correo { get; set; } = string.Empty;
        [MaxLength(50)]
        [Column("telefono")]
        public string? Telefono { get; set; }
        [Required]
        [MaxLength(50)]
        [Column("rol")]
        public string Rol { get; set; } = string.Empty;
    }
    public class LoginDto
    {
        [Required]
        [MaxLength(255)]
        [Column("correo")]
        public string Correo { get; set; } = string.Empty;
        [Required]
        [MaxLength(255)]
        [Column("password")]
        public string Password { get; set; } = string.Empty;
    }
}
