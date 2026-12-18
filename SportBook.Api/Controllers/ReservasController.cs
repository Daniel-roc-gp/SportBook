
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SportBook.Api.Response;
using SportBook.Core.DTOs;
using SportBook.Core.Entities;
using SportBook.Core.Exceptions;
using SportBook.Core.QueryFilters;
using SportBook.Services.Interfaces;
using SportBook.Services.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace SportBook.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservasController : ControllerBase
    {
        private readonly IReservaService _reservaService;
        private readonly IMapper _mapper;

        private readonly CrearReservaDtoValidator _crearValidator;

        private readonly ActualizarEstadoReservaDtoValidator _estadoValidator;

        private readonly ILogger<ReservasController> _logger;

        public ReservasController(
            IMapper mapper,
            IReservaService reservaService,
            CrearReservaDtoValidator crearValidator,
            ActualizarEstadoReservaDtoValidator estadoValidator,
            ILogger<ReservasController> logger)
        {
            _reservaService = reservaService;
            _mapper = mapper;
            _crearValidator = crearValidator;
            _estadoValidator = estadoValidator;
            _logger = logger;
        }

        #region DTO - AutoMapper

        // CONSULTAR TODAS LAS RESERVAS CON FILTROS
        [HttpGet("dto/mapper")]
        public async Task<IActionResult> GetReservasDtoMapper(
            [FromQuery] ReservaQueryFilter? filters)
        {
            try
            {
                var reservas =
                    await _reservaService.GetAllReservasAsync(filters);

                var reservaDto =
                    _mapper.Map<IEnumerable<ReservaDto>>(reservas);

                var response =
                    new ApiResponse<IEnumerable<ReservaDto>>(reservaDto);

                return Ok(response);
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al consultar las reservas.");

                throw new Exception(
                    "Error inesperado al consultar las reservas.", ex);
            }
        }

        // CONSULTAR RESERVA POR ID
        [HttpGet("dto/mapper/{id:long}")]
        public async Task<IActionResult> GetReservaByIdDtoMapper(long id)
        {
            if (id <= 0)
            {
                throw new BusinessException(
                    "El ID debe ser mayor que cero.",
                    HttpStatusCode.BadRequest);
            }

            try
            {
                var reserva =
                    await _reservaService.GetReservaByIdAsync(id);

                if (reserva == null)
                {
                    throw new BusinessException(
                        "Reserva no encontrada.",
                        HttpStatusCode.NotFound);
                }

                var reservaDto =
                    _mapper.Map<ReservaDto>(reserva);

                return Ok(
                    new ApiResponse<ReservaDto>(reservaDto));
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al consultar la reserva {Id}.", id);

                throw new Exception(
                    "Error inesperado al consultar la reserva.", ex);
            }
        }

        // REGISTRAR RESERVA
        [HttpPost("dto/mapper")]
        public async Task<IActionResult> InsertReservaDtoMapper(
            [FromBody] CrearReservaDto reservaDto)
        {
            // Validar el DTO
            var validationResult =
                await _crearValidator.ValidateAsync(reservaDto);

            if (!validationResult.IsValid)
            {
                throw new BusinessException(
                    message: "Error de validación",
                    statusCode: HttpStatusCode.BadRequest,
                    details: validationResult.Errors.Select(e => new
                    {
                        field = e.PropertyName,
                        error = e.ErrorMessage
                    }));
            }

            if (reservaDto.IdUsuario <= 0)
            {
                throw new BusinessException(
                    "Debes indicar un usuario válido.",
                    HttpStatusCode.BadRequest);
            }

            // En la base de datos actual, 2 corresponde a CONFIRMADA.
            // Verificar que este valor siga siendo correcto en MySQL.
            reservaDto.IdEstado = 2;

            try
            {
                var reserva =
                    _mapper.Map<Reserva>(reservaDto);

                reserva.Codigo =
                    Guid.NewGuid().ToString("N")[..20];

                var resultado =
                    await _reservaService.InsertReserva(reserva);

                switch (resultado)
                {
                    case "USER_INVALID":
                        throw new BusinessException(
                            "El usuario no existe o está inactivo.",
                            HttpStatusCode.BadRequest);

                    case "COURT_INVALID":
                    case "COURT_NOT_FOUND":
                        throw new BusinessException(
                            "La cancha no existe o está inactiva.",
                            HttpStatusCode.BadRequest);

                    case "SCHEDULE_INVALID":
                        throw new BusinessException(
                            "El horario no existe o está inactivo.",
                            HttpStatusCode.BadRequest);

                    case "STATE_INVALID":
                        throw new BusinessException(
                            "El estado de reserva no existe.",
                            HttpStatusCode.BadRequest);

                    case "CAPACITY_EXCEEDED":
                        throw new BusinessException(
                            "La cantidad de jugadores supera la capacidad de la cancha.",
                            HttpStatusCode.BadRequest);

                    case "COURT_BLOCKED":
                        throw new BusinessException(
                            "No se puede reservar la cancha porque está bloqueada por mantenimiento.",
                            HttpStatusCode.Conflict);

                    case "SLOT_OCCUPIED":
                        throw new BusinessException(
                            "La cancha ya está reservada para ese día y horario.",
                            HttpStatusCode.Conflict);

                    case "OK":
                        var resultDto =
                            _mapper.Map<ReservaDto>(reserva);

                        return CreatedAtAction(
                            nameof(GetReservaByIdDtoMapper),
                            new { id = reserva.IdReserva },
                            new ApiResponse<ReservaDto>(resultDto));

                    default:
                        throw new Exception(
                            "No se pudo registrar la reserva.");
                }
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al registrar la reserva.");

                throw new Exception(
                    "Error inesperado al registrar la reserva.", ex);
            }
        }

        // ACTUALIZAR RESERVA
        [HttpPut("dto/mapper/{id:long}")]
        public async Task<IActionResult> UpdateReservaDtoMapper(
            long id,
            [FromBody] ReservaDto reservaDto)
        {
            if (id <= 0 || id != reservaDto.IdReserva)
            {
                throw new BusinessException(
                    "El ID de la reserva no coincide.",
                    HttpStatusCode.BadRequest);
            }

            try
            {
                var reserva =
                    await _reservaService.GetReservaByIdAsync(id);

                if (reserva == null)
                {
                    throw new BusinessException(
                        "Reserva no encontrada.",
                        HttpStatusCode.NotFound);
                }

                _mapper.Map(reservaDto, reserva);

                reserva.IdReserva = id;

                await _reservaService.UpdateReserva(reserva);

                var resultDto =
                    _mapper.Map<ReservaDto>(reserva);

                return Ok(
                    new ApiResponse<ReservaDto>(resultDto));
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al actualizar la reserva {Id}.", id);

                throw new Exception(
                    "Error inesperado al actualizar la reserva.", ex);
            }
        }

        // CANCELAR RESERVA
        [HttpPatch("dto/mapper/{id:long}/cancelar")]
        public async Task<IActionResult> CancelarReservaDtoMapper(long id)
        {
            if (id <= 0)
            {
                throw new BusinessException(
                    "El ID debe ser mayor que cero.",
                    HttpStatusCode.BadRequest);
            }

            try
            {
                var resultado =
                    await _reservaService.CancelarReservaAsync(id);

                switch (resultado)
                {
                    case "NOT_FOUND":
                        throw new BusinessException(
                            "Reserva no encontrada.",
                            HttpStatusCode.NotFound);

                    case "CANCEL_STATE_NOT_FOUND":
                    case "STATE_NOT_FOUND":
                        throw new BusinessException(
                            "No existe el estado de cancelación.",
                            HttpStatusCode.BadRequest);

                    case "ALREADY_CANCELLED":
                        throw new BusinessException(
                            "La reserva ya está cancelada.",
                            HttpStatusCode.Conflict);

                    case "CANNOT_CANCEL_COMPLETED":
                        throw new BusinessException(
                            "No se puede cancelar una reserva completada.",
                            HttpStatusCode.Conflict);

                    case "OK":
                        return Ok(
                            new ApiResponse<string>(
                                "Reserva cancelada correctamente."));

                    default:
                        throw new Exception(
                            "No se pudo cancelar la reserva.");
                }
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al cancelar la reserva {Id}.", id);

                throw new Exception(
                    "Error inesperado al cancelar la reserva.", ex);
            }
        }

        // CONSULTAR RESERVAS POR USUARIO
        [HttpGet("dto/mapper/mias/{idUsuario:long}")]
        public async Task<IActionResult> GetMisReservasDtoMapper(
            long idUsuario)
        {
            if (idUsuario <= 0)
            {
                throw new BusinessException(
                    "El ID del usuario no es válido.",
                    HttpStatusCode.BadRequest);
            }

            try
            {
                var reservas =
                    await _reservaService.GetReservasPorUsuarioAsync(
                        idUsuario);

                var reservasDto =
                    _mapper.Map<IEnumerable<ReservaDto>>(reservas);

                var response =
                    new ApiResponse<IEnumerable<ReservaDto>>(reservasDto);

                return Ok(response);
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al consultar reservas del usuario {Id}.",
                    idUsuario);

                throw new Exception(
                    "Error inesperado al consultar las reservas.", ex);
            }
        }

        // ACTUALIZAR ESTADO DE RESERVA
        [HttpPatch("dto/mapper/{id:long}/estado")]
        public async Task<IActionResult> ActualizarEstadoReservaDtoMapper(
            long id,
            [FromBody] ActualizarEstadoReservaDto dto)
        {
            if (id <= 0)
            {
                throw new BusinessException(
                    "El ID debe ser mayor que cero.",
                    HttpStatusCode.BadRequest);
            }

            // Validar el DTO
            var validationResult =
                await _estadoValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                throw new BusinessException(
                    message: "Error de validación",
                    statusCode: HttpStatusCode.BadRequest,
                    details: validationResult.Errors.Select(e => new
                    {
                        field = e.PropertyName,
                        error = e.ErrorMessage
                    }));
            }

            try
            {
                var resultado =
                    await _reservaService.ActualizarEstadoReservaAsync(
                        id,
                        dto.IdEstado);

                switch (resultado)
                {
                    case "NOT_FOUND":
                        throw new BusinessException(
                            "Reserva no encontrada.",
                            HttpStatusCode.NotFound);

                    case "STATE_NOT_FOUND":
                        throw new BusinessException(
                            "El estado indicado no existe.",
                            HttpStatusCode.BadRequest);

                    case "ALREADY_IN_STATE":
                        throw new BusinessException(
                            "La reserva ya tiene ese estado.",
                            HttpStatusCode.Conflict);

                    case "INVALID_TRANSITION":
                        throw new BusinessException(
                            "La transición de estado no está permitida.",
                            HttpStatusCode.Conflict);

                    case "OK":
                        return Ok(
                            new ApiResponse<string>(
                                "Estado de reserva actualizado."));

                    default:
                        throw new Exception(
                            "No se pudo actualizar el estado.");
                }
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al cambiar el estado de la reserva {Id}.", id);

                throw new Exception(
                    "Error inesperado al cambiar el estado.", ex);
            }
        }

        #endregion
    }
}
