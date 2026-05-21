using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaDeportivo.Dtos;
using SistemaDeportivo.IRepository;
using SistemaDeportivo.Models;
using SistemaDeportivo.Patterns.Factory;
using SistemaDeportivo.Services;

namespace SistemaDeportivo.Controller
{
    [ApiController]
    [Route("api/users")]
    [Authorize(Roles = "Admin,Administrador")]
    public class UsersController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarios;
        private readonly IMapper _mapper;
        private readonly IUsuarioFactory _usuarioFactory;
        private readonly IAuditoriaService _auditoria;

        public UsersController(IUsuarioRepository usuarios, IMapper mapper, IUsuarioFactory usuarioFactory, IAuditoriaService auditoria)
        {
            _usuarios = usuarios;
            _mapper = mapper;
            _usuarioFactory = usuarioFactory;
            _auditoria = auditoria;
        }

        [HttpGet("entrenadores")]
        public async Task<ActionResult<IEnumerable<UsuarioDto>>> ObtenerEntrenadores()
        {
            var entrenadores = await _usuarios.ObtenerEntrenadoresAsync();
            return Ok(_mapper.Map<IEnumerable<UsuarioDto>>(entrenadores).Select(OcultarPassword));
        }

        [HttpGet("entrenadores/{id:int}")]
        public async Task<ActionResult<UsuarioDto>> ObtenerEntrenador(int id)
        {
            var usuario = await _usuarios.ObtenerPorIdAsync(id);
            if (usuario is null || usuario.Rol != "Entrenador") return NotFound();
            return Ok(OcultarPassword(_mapper.Map<UsuarioDto>(usuario)));
        }

        [HttpPost("entrenadores")]
        public async Task<ActionResult<UsuarioDto>> CrearEntrenador(CrearUsuarioDto dto)
        {
            if (await _usuarios.ExisteCorreoAsync(dto.Correo))
            {
                return BadRequest(new { mensaje = "El correo ya esta registrado." });
            }

            var entrenador = _usuarioFactory.CrearEntrenador(dto.Nombre, dto.Correo, dto.Password, dto.Telefono);

            await _usuarios.CrearAsync(entrenador);
            _auditoria.Registrar("Creacion de entrenador", $"Usuario {entrenador.IdUsuario} - {entrenador.Correo}");
            return CreatedAtAction(nameof(ObtenerEntrenador), new { id = entrenador.IdUsuario }, OcultarPassword(_mapper.Map<UsuarioDto>(entrenador)));
        }

        [HttpPut("entrenadores/{id:int}")]
        public async Task<ActionResult<UsuarioDto>> ActualizarEntrenador(int id, ActualizarUsuarioDto dto)
        {
            if (await _usuarios.ExisteCorreoAsync(dto.Correo, id))
            {
                return BadRequest(new { mensaje = "El correo ya esta registrado." });
            }

            var usuario = _mapper.Map<Usuario>(dto);
            usuario.Rol = "Entrenador";

            var actualizado = await _usuarios.ActualizarAsync(id, usuario);
            if (actualizado is null) return NotFound();

            _auditoria.Registrar("Actualizacion de entrenador", $"Usuario {id}");
            return Ok(OcultarPassword(_mapper.Map<UsuarioDto>(actualizado)));
        }

        [HttpDelete("entrenadores/{id:int}")]
        public async Task<IActionResult> EliminarEntrenador(int id)
        {
            var eliminado = await _usuarios.EliminarAsync(id);
            if (eliminado) _auditoria.Registrar("Eliminacion de entrenador", $"Usuario {id}");
            return eliminado ? NoContent() : NotFound();
        }

        private static UsuarioDto OcultarPassword(UsuarioDto dto)
        {
            dto.Password = null;
            return dto;
        }
    }
}
