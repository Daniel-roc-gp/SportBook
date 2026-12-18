using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportBook.Api.Response;
using SportBook.Core.DTOs;
using SportBook.Services.Interfaces;

namespace SportBook.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "ADMINISTRADOR")]
    public class ReportesController : ControllerBase
    {
        private readonly IReportesService _reportesService;

        private readonly IMapper _mapper;

        public ReportesController(
            IReportesService reportesService,
            IMapper mapper)
        {
            _reportesService = reportesService;
            _mapper = mapper;
        }

        [HttpGet("dapper/reservas-por-cancha")]
        public async Task<IActionResult> GetReservasPorCancha(
            [FromQuery] int limit = 10)
        {
            if (limit <= 0 || limit > 100)
            {
                throw new SportBook.Core.Exceptions.BusinessException(
                    "El límite debe estar entre 1 y 100.");
            }

            var reportes =
                await _reportesService.GetReservasPorCanchaAsync(limit);

            var resultado =
                _mapper.Map<IEnumerable<ReporteReservasCanchaDto>>(reportes);

            var response =
                new ApiResponse<IEnumerable<ReporteReservasCanchaDto>>(
                    resultado);

            return Ok(response);
        }

        [HttpGet("clientes-frecuentes")]
        public async Task<IActionResult> GetClientesFrecuentes(
            [FromQuery] DateOnly? desde,
            [FromQuery] DateOnly? hasta)
        {
            if (!desde.HasValue || !hasta.HasValue)
            {
                throw new SportBook.Core.Exceptions.BusinessException(
                    "Debes indicar las fechas desde y hasta.",
                    System.Net.HttpStatusCode.BadRequest);
            }

            if (desde.Value > hasta.Value)
            {
                throw new SportBook.Core.Exceptions.BusinessException(
                    "La fecha desde no puede ser posterior a la fecha hasta.",
                    System.Net.HttpStatusCode.BadRequest);
            }

            var reportes = await _reportesService.GetClientesFrecuentesAsync(
                desde.Value,
                hasta.Value);

            var resultado =
                _mapper.Map<IEnumerable<ReporteClientesFrecuentesDto>>(reportes);

            var response =
                new ApiResponse<IEnumerable<ReporteClientesFrecuentesDto>>(
                    resultado);

            return Ok(response);
        }
    }
}