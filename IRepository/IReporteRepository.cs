using SistemaDeportivo.Dtos;

namespace SistemaDeportivo.IRepository
{
    public interface IReporteRepository
    {
        Task<ReporteGeneradoDto> GenerarAsync(DateTime fechaInicio, DateTime fechaFin, int adminId, string tipo);
        Task<string> ExportarCsvAsync(DateTime fechaInicio, DateTime fechaFin);
        Task<byte[]> ExportarPdfAsync(DateTime fechaInicio, DateTime fechaFin);
    }
}
