using SportBook.Core.DTOs;
using SportBook.Core.Entities;
using SportBook.Core.QueryFilters;

namespace SportBook.Services.Interfaces
{
    public interface IReservaService
    {
        Task<IEnumerable<Reserva>> GetAllReservasAsync(
            ReservaQueryFilter? filters = null);
        Task<Reserva?> GetReservaByIdAsync(long id);
        Task<string> InsertReserva(Reserva reserva);
        Task UpdateReserva(Reserva reserva);
        Task<string> CancelarReservaAsync(long id);
        Task<IEnumerable<Reserva>> GetReservasPorUsuarioAsync(
            long idUsuario);
        Task<string> ActualizarEstadoReservaAsync(
            long idReserva,
            long idEstado);
        Task<IEnumerable<DisponibilidadDto>> GetDisponibilidadAsync(
            DateOnly fecha);

        Task<string> CrearBloqueoAsync(BloqueoCancha bloqueo);

        Task<IEnumerable<BloqueoCanchaDto>> GetBloqueosAsync(
            DateOnly? fecha = null,
            long? idCancha = null);
    }
}
