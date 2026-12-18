using System;
using System.Collections.Generic;
using System.Text;
using SportBook.Core.CustomEntities.Reporteria;
using SportBook.Core.Interfaces;
using SportBook.Infrastructure.Queries.Reportes;

namespace SportBook.Infrastructure.Repositories
{
    public class ReportesRepository : IReportesRepository
    {
        private readonly IDapperContext _dapper;

        public ReportesRepository(IDapperContext dapper)
        {
            _dapper = dapper;
        }

        public async Task<IEnumerable<ReporteReservasCancha>>
            GetReservasPorCanchaAsync(int limit = 10)
        {
            try
            {
                return await _dapper.QueryAsync<ReporteReservasCancha>(
                    Reportes.ReservasPorCanchaMySql,
                    new { Limit = limit });
            }
            catch
            {
                throw;
            }
        }

        public async Task<IEnumerable<ReporteClientesFrecuentes>>
            GetClientesFrecuentesAsync(DateOnly desde, DateOnly hasta)
        {
            try
            {
                return await _dapper.QueryAsync<ReporteClientesFrecuentes>(
                    Reportes.ClientesFrecuentesMySql,
                    new
                    {
                        Desde = desde,
                        Hasta = hasta
                    });
            }
            catch
            {
                throw;
            }
        }
    }
}
