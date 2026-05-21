using SistemaDeportivo.Models;

namespace SistemaDeportivo.Reporitory.Jwt
{
    public interface IJwtRepo
    {
        string GenerateToken(Usuario usuario);
    }
}
