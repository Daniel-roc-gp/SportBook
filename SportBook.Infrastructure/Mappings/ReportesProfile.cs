using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using SportBook.Core.CustomEntities.Reporteria;
using SportBook.Core.DTOs;

namespace SportBook.Infrastructure.Mappings
{
    public class ReportesProfile : Profile
    {
        public ReportesProfile()
        {
            CreateMap<ReporteReservasCancha, ReporteReservasCanchaDto>()
                .ReverseMap();

            CreateMap<ReporteClientesFrecuentes, ReporteClientesFrecuentesDto>()
                .ReverseMap();
        }
    }
}
