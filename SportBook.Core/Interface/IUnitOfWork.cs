
using SportBook.Core.Entities;
using System.Data;

namespace SportBook.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IBaseRepository<Cancha> CanchaRepository { get; }
        IBaseRepository<Reserva> ReservaRepository { get; }
        IBaseRepository<Usuario> UsuarioRepository { get; }
        IBaseRepository<AuditoriaReserva> AuditoriaReservaRepository { get; }
        IBaseRepository<Horario> HorarioRepository { get; }
        IBaseRepository<EstadoReserva> EstadoReservaRepository { get; }
        IBaseRepository<Rol> RolRepository { get; }
        IBaseRepository<TipoCancha> TipoCanchaRepository { get; }

        IReportesRepository ReportesRepository { get; }

        IBaseRepository<BloqueoCancha> BloqueoCanchaRepository { get; }

        void SaveChanges();

        Task SaveChangesAsync();

        Task BeginTransactionAsync();

        Task CommitAsync();

        Task RollbackAsync();

        IDbConnection? GetDbConnection();

        IDbTransaction? GetDbTransaction();
    }
}
