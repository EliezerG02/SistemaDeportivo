using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaDeportivo.Dtos;
using SistemaDeportivo.IRepository;
using System.Security.Claims;
using System.Text;

namespace SistemaDeportivo.Controller
{
    [ApiController]
    [Route("api/reportes")]
    [Authorize(Roles = "Admin,Administrador")]
    public class ReportesController : ControllerBase
    {
        private readonly IReporteRepository _reportes;

        public ReportesController(IReporteRepository reportes)
        {
            _reportes = reportes;
        }

        [HttpPost("generar")]
        public async Task<ActionResult<ReporteGeneradoDto>> Generar(GenerarReporteDto dto)
        {
            if (dto.FechaFin.Date < dto.FechaInicio.Date)
            {
                return BadRequest(new { mensaje = "La fecha fin debe ser mayor o igual a la fecha inicio." });
            }

            var adminId = ObtenerUsuarioId();
            var reporte = await _reportes.GenerarAsync(dto.FechaInicio, dto.FechaFin, adminId, dto.Tipo);
            return Ok(reporte);
        }

        [HttpGet("exportar")]
        public async Task<IActionResult> Exportar([FromQuery] string formato = "csv", [FromQuery] DateTime? fechaInicio = null, [FromQuery] DateTime? fechaFin = null)
        {
            var inicio = fechaInicio ?? DateTime.Today.AddMonths(-1);
            var fin = fechaFin ?? DateTime.Today;

            if (formato.Equals("pdf", StringComparison.OrdinalIgnoreCase))
            {
                var pdf = await _reportes.ExportarPdfAsync(inicio, fin);
                return File(pdf, "application/pdf", $"reporte-{inicio:yyyyMMdd}-{fin:yyyyMMdd}.pdf");
            }

            var csv = await _reportes.ExportarCsvAsync(inicio, fin);
            return File(Encoding.UTF8.GetBytes(csv), "text/csv", $"reporte-{inicio:yyyyMMdd}-{fin:yyyyMMdd}.csv");
        }

        private int ObtenerUsuarioId()
        {
            var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(id, out var usuarioId) ? usuarioId : 0;
        }
    }
}
