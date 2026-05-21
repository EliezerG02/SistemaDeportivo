using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SistemaDeportivo.Dtos;
using SistemaDeportivo.IRepository;
using SistemaDeportivo.Patterns.Factory;
using SistemaDeportivo.Reporitory.Jwt;
using SistemaDeportivo.Services;

namespace SistemaDeportivo.Controller
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarios;
        private readonly IJwtRepo _jwt;
        private readonly IMapper _mapper;
        private readonly IUsuarioFactory _usuarioFactory;
        private readonly IAuditoriaService _auditoria;

        public AuthController(IUsuarioRepository usuarios, IJwtRepo jwt, IMapper mapper, IUsuarioFactory usuarioFactory, IAuditoriaService auditoria)
        {
            _usuarios = usuarios;
            _jwt = jwt;
            _mapper = mapper;
            _usuarioFactory = usuarioFactory;
            _auditoria = auditoria;
        }

        [HttpPost("register")]
        public async Task<ActionResult<UsuarioDto>> Register(RegisterDto dto)
        {
            if (await _usuarios.ExisteCorreoAsync(dto.Correo))
            {
                return BadRequest(new { mensaje = "El correo ya esta registrado." });
            }

            var usuario = _usuarioFactory.CrearCliente(dto.Nombre, dto.Correo, dto.Password, dto.Telefono);

            await _usuarios.CrearAsync(usuario);
            _auditoria.Registrar("Registro de cliente", $"Usuario {usuario.IdUsuario} - {usuario.Correo}");
            var respuesta = _mapper.Map<UsuarioDto>(usuario);
            respuesta.Password = null;

            return CreatedAtAction(nameof(Register), new { id = usuario.IdUsuario }, respuesta);
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
        {
            var usuario = await _usuarios.ObtenerPorCorreoAsync(dto.Correo);
            if (usuario is null || !PasswordValido(dto.Password, usuario.Password))
            {
                return Unauthorized(new { mensaje = "Credenciales invalidas." });
            }

            var usuarioDto = _mapper.Map<UsuarioDto>(usuario);
            usuarioDto.Password = null;
            _auditoria.Registrar("Inicio de sesion", $"Usuario {usuario.IdUsuario} - Rol {usuario.Rol}");

            return Ok(new AuthResponseDto
            {
                Token = _jwt.GenerateToken(usuario),
                Usuario = usuarioDto
            });
        }

        private static bool PasswordValido(string password, string hash)
        {
            if (hash.StartsWith("$2"))
            {
                return BCrypt.Net.BCrypt.Verify(password, hash);
            }

            return password == hash;
        }
    }
}
