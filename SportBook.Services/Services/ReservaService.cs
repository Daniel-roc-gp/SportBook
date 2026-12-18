using SportBook.Core.DTOs;
using SportBook.Core.Entities;
using SportBook.Core.Exceptions;
using SportBook.Core.Interfaces;
using SportBook.Core.QueryFilters;
using SportBook.Services.Interfaces;
using System.Net;

namespace SportBook.Services.Services
{
    public class ReservaService : IReservaService
    {
        public readonly IUnitOfWork _unitOfWork;

        public ReservaService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Reserva>> GetAllReservasAsync(
            ReservaQueryFilter? filters = null)
        {
            var reservas =
                await _unitOfWork.ReservaRepository.GetAll();

            if (filters == null)
                return reservas;

            if (filters.IdUsuario.HasValue)
            {
                reservas = reservas.Where(x =>
                    x.IdUsuario == filters.IdUsuario.Value);
            }

            if (filters.IdCancha.HasValue)
            {
                reservas = reservas.Where(x =>
                    x.IdCancha == filters.IdCancha.Value);
            }

            if (filters.IdEstado.HasValue)
            {
                reservas = reservas.Where(x =>
                    x.IdEstado == filters.IdEstado.Value);
            }

            if (filters.Fecha.HasValue)
            {
                reservas = reservas.Where(x =>
                    x.Fecha == filters.Fecha.Value);
            }

            return reservas.OrderByDescending(x => x.Fecha);
        }

        public async Task<Reserva?> GetReservaByIdAsync(long id)
        {
            return await _unitOfWork.ReservaRepository.GetById(id);
        }

        public async Task<string> InsertReserva(Reserva reserva)
        {
            var usuario =
                await _unitOfWork.UsuarioRepository.GetById(
                    reserva.IdUsuario);

            if (usuario == null || usuario.Activo != true)
            {
                return "USER_INVALID";
            }

            var cancha =
                await _unitOfWork.CanchaRepository.GetById(
                    reserva.IdCancha);

            if (cancha == null || cancha.Activa != true)
            {
                return "COURT_INVALID";
            }

            var horario =
                await _unitOfWork.HorarioRepository.GetById(
                    reserva.IdHorario);

            if (horario == null || horario.Activo != true)
            {
                return "SCHEDULE_INVALID";
            }

            var estado =
                await _unitOfWork.EstadoReservaRepository.GetById(
                    reserva.IdEstado);

            if (estado == null)
            {
                return "STATE_INVALID";
            }

            if (reserva.Jugadores <= 0)
            {
                throw new BusinessException(
                    "Debe existir al menos un jugador.");
            }

            if (reserva.Jugadores > cancha.Capacidad)
            {
                return "CAPACITY_EXCEEDED";
            }

            var bloqueos = await _unitOfWork.BloqueoCanchaRepository.GetAll();

            var canchaBloqueada = bloqueos.Any(b =>
                b.IdCancha == reserva.IdCancha &&
                b.IdHorario == reserva.IdHorario &&
                b.Fecha == reserva.Fecha);

            if (canchaBloqueada)
                return "COURT_BLOCKED";

            var reservas =
                await _unitOfWork.ReservaRepository.GetAll();

            foreach (var existente in reservas.Where(x =>
                x.IdCancha == reserva.IdCancha &&
                x.IdHorario == reserva.IdHorario &&
                x.Fecha == reserva.Fecha))
            {
                var estadoExistente =
                    await _unitOfWork.EstadoReservaRepository
                        .GetById(existente.IdEstado);

                if (estadoExistente != null &&
                    !estadoExistente.Nombre.Equals(
                        "CANCELADA",
                        StringComparison.OrdinalIgnoreCase))
                {
                    return "SLOT_OCCUPIED";
                }
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                await _unitOfWork.ReservaRepository.Add(reserva);

                // Necesitamos el ID de la reserva para la auditoría.
                await _unitOfWork.SaveChangesAsync();

                var auditoria = new AuditoriaReserva
                {
                    IdReserva = reserva.IdReserva,
                    Accion = "CREACION_RESERVA",
                    Detalle = "Reserva creada correctamente."
                };

                await _unitOfWork.AuditoriaReservaRepository.Add(auditoria);

                await _unitOfWork.CommitAsync();

                return "OK";
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task UpdateReserva(Reserva reserva)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                _unitOfWork.ReservaRepository.Update(reserva);

                var auditoria = new AuditoriaReserva
                {
                    IdReserva = reserva.IdReserva,
                    Accion = "ACTUALIZACION_RESERVA",
                    Detalle = "Reserva actualizada correctamente."
                };

                await _unitOfWork.AuditoriaReservaRepository.Add(auditoria);

                await _unitOfWork.CommitAsync();
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<string> CancelarReservaAsync(long id)
        {
            var reserva =
                await _unitOfWork.ReservaRepository.GetById(id);

            if (reserva == null)
                return "NOT_FOUND";

            var estadoActual =
                await _unitOfWork.EstadoReservaRepository
                    .GetById(reserva.IdEstado);

            if (estadoActual == null)
                return "STATE_NOT_FOUND";

            var nombreActual =
                estadoActual.Nombre.ToUpperInvariant();

            if (nombreActual == "CANCELADA")
                return "ALREADY_CANCELLED";

            if (nombreActual == "COMPLETADA")
                return "CANNOT_CANCEL_COMPLETED";

            var estados =
                await _unitOfWork.EstadoReservaRepository.GetAll();

            var cancelado = estados.FirstOrDefault(x =>
                x.Nombre.Equals(
                    "CANCELADA",
                    StringComparison.OrdinalIgnoreCase));

            if (cancelado == null)
                return "CANCEL_STATE_NOT_FOUND";

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                reserva.IdEstado = cancelado.IdEstado;

                _unitOfWork.ReservaRepository.Update(reserva);

                await _unitOfWork.AuditoriaReservaRepository.Add(
                    new AuditoriaReserva
                    {
                        IdReserva = reserva.IdReserva,
                        Accion = "CANCELACION_RESERVA",
                        Detalle = "La reserva fue cancelada."
                    });

                await _unitOfWork.CommitAsync();

                return "OK";
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<Reserva>> GetReservasPorUsuarioAsync(
            long idUsuario)
        {
            var reservas =
                await _unitOfWork.ReservaRepository.GetAll();

            return reservas
                .Where(x => x.IdUsuario == idUsuario)
                .OrderByDescending(x => x.Fecha);
        }

        public async Task<string> ActualizarEstadoReservaAsync(
            long idReserva,
            long idEstado)
        {
            var reserva =
                await _unitOfWork.ReservaRepository.GetById(idReserva);

            if (reserva == null)
                return "NOT_FOUND";

            var estadoActual =
                await _unitOfWork.EstadoReservaRepository
                    .GetById(reserva.IdEstado);

            var nuevoEstado =
                await _unitOfWork.EstadoReservaRepository
                    .GetById(idEstado);

            if (estadoActual == null || nuevoEstado == null)
                return "STATE_NOT_FOUND";

            var actual = estadoActual.Nombre.ToUpperInvariant();

            var nuevo = nuevoEstado.Nombre.ToUpperInvariant();

            if (actual == nuevo)
                return "ALREADY_IN_STATE";

            var permitido =
                (actual == "PENDIENTE" &&
                    (nuevo == "CONFIRMADA" || nuevo == "CANCELADA")) ||
                (actual == "CONFIRMADA" &&
                    (nuevo == "CANCELADA" || nuevo == "COMPLETADA"));

            if (!permitido)
                return "INVALID_TRANSITION";

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                reserva.IdEstado = idEstado;

                _unitOfWork.ReservaRepository.Update(reserva);

                await _unitOfWork.AuditoriaReservaRepository.Add(
                    new AuditoriaReserva
                    {
                        IdReserva = idReserva,
                        Accion = "CAMBIO_ESTADO_RESERVA",
                        Detalle = $"Cambio de estado: {actual} a {nuevo}."
                    });

                await _unitOfWork.CommitAsync();

                return "OK";
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<DisponibilidadDto>> GetDisponibilidadAsync(
            DateOnly fecha)
        {
            var canchas =
                await _unitOfWork.CanchaRepository.GetAll();

            var horarios =
                await _unitOfWork.HorarioRepository.GetAll();

            var reservas =
                await _unitOfWork.ReservaRepository.GetAll();

            var bloqueos =
                await _unitOfWork.BloqueoCanchaRepository.GetAll();

            var tipos =
                await _unitOfWork.TipoCanchaRepository.GetAll();

            var estados =
                await _unitOfWork.EstadoReservaRepository.GetAll();

            var resultado = new List<DisponibilidadDto>();

            foreach (var cancha in canchas.Where(x => x.Activa == true))
            {
                var tipo = tipos.FirstOrDefault(
                    x => x.IdTipoCancha == cancha.IdTipoCancha);

                foreach (var horario in horarios.Where(x => x.Activo == true))
                {
                    var reserva = reservas.FirstOrDefault(r =>
                        r.IdCancha == cancha.IdCancha &&
                        r.IdHorario == horario.IdHorario &&
                        r.Fecha == fecha &&
                        estados.Any(e =>
                            e.IdEstado == r.IdEstado &&
                            !e.Nombre.Equals(
                                "CANCELADA",
                                StringComparison.OrdinalIgnoreCase)));

                    var bloqueada = bloqueos.Any(b =>
                            b.IdCancha == cancha.IdCancha &&
                            b.IdHorario == horario.IdHorario &&
                            b.Fecha == fecha);

                    if (reserva == null && !bloqueada)
                    {
                        resultado.Add(new DisponibilidadDto
                        {
                            IdCancha = cancha.IdCancha,
                            NombreCancha = cancha.Nombre,
                            TipoCancha = tipo?.Nombre ?? string.Empty,
                            Capacidad = cancha.Capacidad,
                            Techada = cancha.Techada,
                            PrecioHora = cancha.PrecioHora,
                            IdHorario = horario.IdHorario,
                            HoraInicio = horario.HoraInicio.ToString(),
                            HoraFin = horario.HoraFin.ToString()
                        });
                    }
                }
            }

            return resultado;
        }
        public async Task<string> CrearBloqueoAsync(BloqueoCancha bloqueo)
        {
            var cancha = await _unitOfWork.CanchaRepository
                .GetById(bloqueo.IdCancha);

            if (cancha == null || cancha.Activa != true)
                return "COURT_INVALID";

            var horario = await _unitOfWork.HorarioRepository
                .GetById(bloqueo.IdHorario);

            if (horario == null || horario.Activo != true)
                return "SCHEDULE_INVALID";

            var bloqueos = await _unitOfWork.BloqueoCanchaRepository.GetAll();

            if (bloqueos.Any(b =>
                b.IdCancha == bloqueo.IdCancha &&
                b.IdHorario == bloqueo.IdHorario &&
                b.Fecha == bloqueo.Fecha))
                return "BLOCK_ALREADY_EXISTS";

            var reservas = await _unitOfWork.ReservaRepository.GetAll();
            var estados = await _unitOfWork.EstadoReservaRepository.GetAll();

            var reservaExistente = reservas.Any(r =>
                r.IdCancha == bloqueo.IdCancha &&
                r.IdHorario == bloqueo.IdHorario &&
                r.Fecha == bloqueo.Fecha &&
                estados.Any(e =>
                    e.IdEstado == r.IdEstado &&
                    !e.Nombre.Equals(
                        "CANCELADA",
                        StringComparison.OrdinalIgnoreCase)));

            if (reservaExistente)
                return "SLOT_OCCUPIED";

            await _unitOfWork.BloqueoCanchaRepository.Add(bloqueo);
            await _unitOfWork.SaveChangesAsync();

            return "OK";
        }

        public async Task<IEnumerable<BloqueoCanchaDto>> GetBloqueosAsync(
            DateOnly? fecha = null,
            long? idCancha = null)
        {
            var bloqueos = await _unitOfWork.BloqueoCanchaRepository.GetAll();
            var canchas = await _unitOfWork.CanchaRepository.GetAll();
            var horarios = await _unitOfWork.HorarioRepository.GetAll();

            var resultado =
                from b in bloqueos
                join c in canchas on b.IdCancha equals c.IdCancha
                join h in horarios on b.IdHorario equals h.IdHorario
                where (!fecha.HasValue || b.Fecha == fecha.Value)
                   && (!idCancha.HasValue || b.IdCancha == idCancha.Value)
                orderby b.Fecha
                select new BloqueoCanchaDto
                {
                    IdBloqueo = b.IdBloqueo,
                    IdCancha = b.IdCancha,
                    NombreCancha = c.Nombre,
                    IdHorario = b.IdHorario,
                    HoraInicio = h.HoraInicio.ToString(),
                    HoraFin = h.HoraFin.ToString(),
                    Fecha = b.Fecha,
                    Motivo = b.Motivo
                };

            return resultado.ToList();
        }
    }
}
