using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaDeportivo.Dtos;
using SistemaDeportivo.IRepository;
using System.Security.Claims;

namespace SistemaDeportivo.Controller
{
    [ApiController]
    [Route("api/reservas")]
    [Authorize]
    public class ReservasController : ControllerBase
    {
        private readonly IReservaRepository _reservas;
        private readonly IMapper _mapper;

        public ReservasController(IReservaRepository reservas, IMapper mapper)
        {
            _reservas = reservas;
            _mapper = mapper;
        }

        [HttpGet("mis-reservas")]
        [Authorize(Roles = "Cliente,Admin,Administrador")]
        public async Task<ActionResult<IEnumerable<ReservaDto>>> MisReservas()
        {
            var usuarioId = ObtenerUsuarioId();
            var reservas = await _reservas.ObtenerPorUsuarioAsync(usuarioId);
            return Ok(_mapper.Map<IEnumerable<ReservaDto>>(reservas));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ReservaDto>> ObtenerPorId(int id)
        {
            var reserva = await _reservas.ObtenerPorIdAsync(id);
            return reserva is null ? NotFound() : Ok(_mapper.Map<ReservaDto>(reserva));
        }

        [HttpPost]
        [Authorize(Roles = "Cliente,Admin,Administrador")]
        public async Task<ActionResult<ReservaDto>> Crear(CrearReservaDto dto)
        {
            var usuarioId = dto.IdUsuario ?? ObtenerUsuarioId();
            var resultado = await _reservas.CrearAsync(usuarioId, dto.IdActividad);
            if (!resultado.Ok) return BadRequest(new { mensaje = resultado.Mensaje });

            return CreatedAtAction(nameof(ObtenerPorId), new { id = resultado.Reserva!.IdReserva }, new
            {
                mensaje = resultado.Mensaje,
                reserva = _mapper.Map<ReservaDto>(resultado.Reserva)
            });
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Cliente,Admin,Administrador")]
        public async Task<IActionResult> Cancelar(int id)
        {
            var usuarioId = ObtenerUsuarioId();
            var esAdmin = User.IsInRole("Admin") || User.IsInRole("Administrador");
            var resultado = await _reservas.CancelarAsync(id, usuarioId, esAdmin);
            return resultado.Ok ? Ok(new { mensaje = resultado.Mensaje }) : BadRequest(new { mensaje = resultado.Mensaje });
        }

        [HttpPut("{id:int}/asistencia")]
        [Authorize(Roles = "Entrenador,Admin,Administrador")]
        public async Task<ActionResult<ReservaDto>> MarcarAsistencia(int id, MarcarAsistenciaDto dto)
        {
            var resultado = await _reservas.MarcarAsistenciaAsync(id, dto.Asistencia);
            if (!resultado.Ok) return BadRequest(new { mensaje = resultado.Mensaje });

            return Ok(new
            {
                mensaje = resultado.Mensaje,
                reserva = _mapper.Map<ReservaDto>(resultado.Reserva)
            });
        }

        private int ObtenerUsuarioId()
        {
            var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(id, out var usuarioId) ? usuarioId : 0;
        }
    }
}
