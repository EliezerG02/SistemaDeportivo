using Microsoft.EntityFrameworkCore;
using SistemaDeportivo.Data;
using SistemaDeportivo.Dtos;
using SistemaDeportivo.IRepository;
using SistemaDeportivo.Models;
using System.Text;

namespace SistemaDeportivo.Repository
{
    public class ReporteRepository : IReporteRepository
    {
        private readonly ApplicationDbContext _context;

        public ReporteRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ReporteGeneradoDto> GenerarAsync(DateTime fechaInicio, DateTime fechaFin, int adminId, string tipo)
        {
            var reservas = await _context.Reservas
                .Include(r => r.Actividad)
                .Include(r => r.Usuario)
                .Where(r => r.Actividad.HorarioInicio.Date >= fechaInicio.Date && r.Actividad.HorarioInicio.Date <= fechaFin.Date)
                .ToListAsync();

            var asistencia = reservas
                .GroupBy(r => new { r.Actividad.IdActividad, r.Actividad.Nombre })
                .Select(g => new ReporteActividadDto
                {
                    IdActividad = g.Key.IdActividad,
                    Actividad = g.Key.Nombre,
                    CuposOcupados = g.Count(),
                    AsistenciaReal = g.Count(r => r.Asistencia),
                    PorcentajeAsistencia = g.Any() ? Math.Round((decimal)g.Count(r => r.Asistencia) * 100 / g.Count(), 2) : 0
                })
                .OrderByDescending(r => r.CuposOcupados)
                .ToList();

            var usoCliente = reservas
                .GroupBy(r => new { r.Usuario.IdUsuario, r.Usuario.Nombre })
                .Select(g => new ReporteUsoClienteDto
                {
                    IdUsuario = g.Key.IdUsuario,
                    Cliente = g.Key.Nombre,
                    TotalReservas = g.Count(),
                    Asistencias = g.Count(r => r.Asistencia)
                })
                .OrderByDescending(r => r.TotalReservas)
                .ToList();

            _context.Reportes.Add(new Reporte
            {
                Tipo = tipo,
                FechaInicio = fechaInicio.Date,
                FechaFin = fechaFin.Date,
                Formato = "JSON",
                IdAdmin = adminId
            });
            await _context.SaveChangesAsync();

            return new ReporteGeneradoDto
            {
                FechaInicio = fechaInicio.Date,
                FechaFin = fechaFin.Date,
                AsistenciaPorActividad = asistencia,
                UsoPorCliente = usoCliente,
                TopActividades = asistencia.Take(5)
            };
        }

        public async Task<string> ExportarCsvAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            var reservas = await _context.Reservas
                .Include(r => r.Actividad)
                .Where(r => r.Actividad.HorarioInicio.Date >= fechaInicio.Date && r.Actividad.HorarioInicio.Date <= fechaFin.Date)
                .ToListAsync();

            var csv = new StringBuilder();
            csv.AppendLine("Actividad,CuposOcupados,AsistenciaReal,PorcentajeAsistencia");
            foreach (var item in reservas.GroupBy(r => new { r.Actividad.IdActividad, r.Actividad.Nombre }))
            {
                var total = item.Count();
                var presentes = item.Count(r => r.Asistencia);
                var porcentaje = total > 0 ? Math.Round((decimal)presentes * 100 / total, 2) : 0;
                csv.AppendLine($"\"{item.Key.Nombre}\",{total},{presentes},{porcentaje}");
            }

            return csv.ToString();
        }

        public async Task<byte[]> ExportarPdfAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            var csv = await ExportarCsvAsync(fechaInicio, fechaFin);
            var lineas = csv.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries)
                .Take(28)
                .Select(EscaparPdf)
                .ToList();

            var contenido = new StringBuilder();
            contenido.AppendLine("BT");
            contenido.AppendLine("/F1 11 Tf");
            contenido.AppendLine("50 780 Td");
            contenido.AppendLine($"(Reporte de asistencia {fechaInicio:yyyy-MM-dd} a {fechaFin:yyyy-MM-dd}) Tj");
            contenido.AppendLine("0 -22 Td");
            foreach (var linea in lineas)
            {
                contenido.AppendLine($"({linea}) Tj");
                contenido.AppendLine("0 -16 Td");
            }
            contenido.AppendLine("ET");

            return CrearPdfSimple(contenido.ToString());
        }

        private static byte[] CrearPdfSimple(string stream)
        {
            var objetos = new List<string>
            {
                "1 0 obj << /Type /Catalog /Pages 2 0 R >> endobj\n",
                "2 0 obj << /Type /Pages /Kids [3 0 R] /Count 1 >> endobj\n",
                "3 0 obj << /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >> endobj\n",
                "4 0 obj << /Type /Font /Subtype /Type1 /BaseFont /Helvetica >> endobj\n",
                $"5 0 obj << /Length {Encoding.ASCII.GetByteCount(stream)} >> stream\n{stream}\nendstream endobj\n"
            };

            var pdf = new StringBuilder("%PDF-1.4\n");
            var offsets = new List<int> { 0 };
            foreach (var obj in objetos)
            {
                offsets.Add(Encoding.ASCII.GetByteCount(pdf.ToString()));
                pdf.Append(obj);
            }

            var xref = Encoding.ASCII.GetByteCount(pdf.ToString());
            pdf.AppendLine("xref");
            pdf.AppendLine($"0 {offsets.Count}");
            pdf.AppendLine("0000000000 65535 f ");
            foreach (var offset in offsets.Skip(1))
            {
                pdf.AppendLine($"{offset:0000000000} 00000 n ");
            }
            pdf.AppendLine("trailer << /Size 6 /Root 1 0 R >>");
            pdf.AppendLine("startxref");
            pdf.AppendLine(xref.ToString());
            pdf.Append("%%EOF");

            return Encoding.ASCII.GetBytes(pdf.ToString());
        }

        private static string EscaparPdf(string texto) =>
            texto.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
    }
}
