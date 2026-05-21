using System.ComponentModel.DataAnnotations;

namespace SistemaDeportivo.Dtos
{
    public class RegisterDto
    {
        [Required]
        [MaxLength(255)]
        public string Nombre { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Correo { get; set; } = string.Empty;
        [Required]
        [MinLength(6)]
        [MaxLength(255)]
        public string Password { get; set; } = string.Empty;
        [MaxLength(50)]
        public string? Telefono { get; set; }
    }

    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public UsuarioDto Usuario { get; set; } = new();
    }
}
