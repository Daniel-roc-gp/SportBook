using SportBook.Core.CustomEntities.Reporteria;

namespace SportBook.Services.Interfaces
{
    public interface IReportesService
    {
        Task<IEnumerable<ReporteReservasCancha>>
            GetReservasPorCanchaAsync(int limit = 10);

        Task<IEnumerable<ReporteClientesFrecuentes>>
            GetClientesFrecuentesAsync(
                DateOnly desde,
                DateOnly hasta);
    }
}