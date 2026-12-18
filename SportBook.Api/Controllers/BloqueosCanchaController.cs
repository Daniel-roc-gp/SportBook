using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportBook.Api.Response;
using SportBook.Core.DTOs;
using SportBook.Core.Entities;
using SportBook.Core.Exceptions;
using SportBook.Services.Interfaces;
using System.Net;

namespace SportBook.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "ADMINISTRADOR")]
    public class BloqueosCanchaController : ControllerBase
    {
        private readonly IReservaService _reservaService;

        public BloqueosCanchaController(
            IReservaService reservaService)
        {
            _reservaService = reservaService;
        }

        [HttpPost]
        public async Task<IActionResult> CrearBloqueo(
            [FromBody] CrearBloqueoCanchaDto dto)
        {
            if (dto.IdCancha <= 0 || dto.IdHorario <= 0)
            {
                throw new BusinessException(
                    "Debes indicar una cancha y un horario válidos.",
                    HttpStatusCode.BadRequest);
            }

            if (string.IsNullOrWhiteSpace(dto.Motivo) ||
                dto.Motivo.Trim().Length > 250)
            {
                throw new BusinessException(
                    "El motivo es obligatorio y no debe superar los 250 caracteres.",
                    HttpStatusCode.BadRequest);
            }

            var bloqueo = new BloqueoCancha
            {
                IdCancha = dto.IdCancha,
                IdHorario = dto.IdHorario,
                Fecha = dto.Fecha,
                Motivo = dto.Motivo.Trim()
            };

            var resultado =
                await _reservaService.CrearBloqueoAsync(bloqueo);

            switch (resultado)
            {
                case "COURT_INVALID":
                    throw new BusinessException(
                        "La cancha no existe o está inactiva.",
                        HttpStatusCode.BadRequest);

                case "SCHEDULE_INVALID":
                    throw new BusinessException(
                        "El horario no existe o está inactivo.",
                        HttpStatusCode.BadRequest);

                case "BLOCK_ALREADY_EXISTS":
                    throw new BusinessException(
                        "Ya existe un bloqueo para esa cancha, fecha y horario.",
                        HttpStatusCode.Conflict);

                case "SLOT_OCCUPIED":
                    throw new BusinessException(
                        "No se puede bloquear el horario porque ya tiene una reserva.",
                        HttpStatusCode.Conflict);

                case "OK":
                    return StatusCode(
                        201,
                        new ApiResponse<string>(
                            "Bloqueo registrado correctamente."));

                default:
                    throw new Exception(
                        "No se pudo registrar el bloqueo.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetBloqueos(
            [FromQuery] DateOnly? fecha,
            [FromQuery] long? idCancha)
        {
            if (idCancha.HasValue && idCancha.Value <= 0)
            {
                throw new BusinessException(
                    "El ID de la cancha no es válido.",
                    HttpStatusCode.BadRequest);
            }

            var bloqueos =
                await _reservaService.GetBloqueosAsync(
                    fecha,
                    idCancha);

            return Ok(
                new ApiResponse<IEnumerable<BloqueoCanchaDto>>(
                    bloqueos));
        }
    }
}