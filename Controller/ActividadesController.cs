using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaDeportivo.Dtos;
using SistemaDeportivo.IRepository;
using SistemaDeportivo.Models;

namespace SistemaDeportivo.Controller
{
    [ApiController]
    [Route("api/actividades")]
    public class ActividadesController : ControllerBase
    {
        private readonly IActividadRepository _actividades;
        private readonly IMapper _mapper;

        public ActividadesController(IActividadRepository actividades, IMapper mapper)
        {
            _actividades = actividades;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ActividadDto>>> ObtenerTodas()
        {
            var actividades = await _actividades.ObtenerTodasAsync();
            return Ok(_mapper.Map<IEnumerable<ActividadDto>>(actividades));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ActividadDto>> ObtenerPorId(int id)
        {
            var actividad = await _actividades.ObtenerPorIdAsync(id);
            return actividad is null ? NotFound() : Ok(_mapper.Map<ActividadDto>(actividad));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Administrador")]
        public async Task<ActionResult<ActividadDto>> Crear(CrearActividadDto dto)
        {
            if (dto.HorarioFin <= dto.HorarioInicio)
            {
                return BadRequest(new { mensaje = "El horario de fin debe ser mayor al horario de inicio." });
            }

            var actividad = _mapper.Map<Actividad>(dto);
            var creada = await _actividades.CrearAsync(actividad);
            var completa = await _actividades.ObtenerPorIdAsync(creada.IdActividad);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creada.IdActividad }, _mapper.Map<ActividadDto>(completa));
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Administrador")]
        public async Task<ActionResult<ActividadDto>> Actualizar(int id, ActualizarActividadDto dto)
        {
            if (dto.HorarioFin <= dto.HorarioInicio)
            {
                return BadRequest(new { mensaje = "El horario de fin debe ser mayor al horario de inicio." });
            }

            var actividad = _mapper.Map<Actividad>(dto);
            actividad.CupoDisponible = dto.CupoDisponible ?? dto.CupoMaximo;
            var actualizada = await _actividades.ActualizarAsync(id, actividad);
            return actualizada is null ? NotFound() : Ok(_mapper.Map<ActividadDto>(actualizada));
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin,Administrador")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var eliminado = await _actividades.EliminarAsync(id);
            return eliminado ? NoContent() : NotFound();
        }

        [HttpGet("{id:int}/inscritos")]
        [Authorize(Roles = "Entrenador,Admin,Administrador")]
        public async Task<ActionResult<IEnumerable<InscritoDto>>> ObtenerInscritos(int id)
        {
            var inscritos = await _actividades.ObtenerInscritosAsync(id);
            return Ok(inscritos.Select(r => new InscritoDto
            {
                IdReserva = r.IdReserva,
                IdUsuario = r.IdUsuario,
                Nombre = r.Usuario.Nombre,
                Correo = r.Usuario.Correo,
                Asistencia = r.Asistencia,
                Estado = r.Estado
            }));
        }
    }
}
