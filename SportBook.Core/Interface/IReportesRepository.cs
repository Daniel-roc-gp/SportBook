using System;
using System.Collections.Generic;
using System.Text;
using SportBook.Core.CustomEntities.Reporteria;

namespace SportBook.Core.Interfaces
{
    public interface IReportesRepository
    {
        Task<IEnumerable<ReporteReservasCancha>>
            GetReservasPorCanchaAsync(int limit = 10);

        Task<IEnumerable<ReporteClientesFrecuentes>>
            GetClientesFrecuentesAsync(
                DateOnly desde,
                DateOnly hasta);
    }
}
