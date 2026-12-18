using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SportBook.Core.Entities;
using SportBook.Core.Interfaces;
using SportBook.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace SportBook.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly SportBookDbContext _context;

        private readonly IDapperContext _dapper;

        private IBaseRepository<Cancha>? _canchaRepository;
        private IBaseRepository<Reserva>? _reservaRepository;
        private IBaseRepository<Usuario>? _usuarioRepository;
        private IBaseRepository<AuditoriaReserva>? _auditoriaReservaRepository;
        private IBaseRepository<Horario>? _horarioRepository;
        private IBaseRepository<EstadoReserva>? _estadoReservaRepository;
        private IBaseRepository<Rol>? _rolRepository;
        private IBaseRepository<TipoCancha>? _tipoCanchaRepository;
        private IBaseRepository<BloqueoCancha>? _bloqueoCanchaRepository;

        private IDbContextTransaction? _efTransaction;

        private readonly IReportesRepository _reportesRepository;

        public UnitOfWork(
            SportBookDbContext context,
            IDapperContext dapper)
        {
            _context = context;
            _dapper = dapper;

            _reportesRepository = new ReportesRepository(_dapper);
        }

        public IBaseRepository<Cancha> CanchaRepository =>
            _canchaRepository ??=
                new BaseRepository<Cancha>(_context);

        public IBaseRepository<Reserva> ReservaRepository =>
            _reservaRepository ??=
                new BaseRepository<Reserva>(_context);

        public IBaseRepository<Usuario> UsuarioRepository =>
            _usuarioRepository ??=
                new BaseRepository<Usuario>(_context);

        public IBaseRepository<AuditoriaReserva> AuditoriaReservaRepository =>
            _auditoriaReservaRepository ??=
                new BaseRepository<AuditoriaReserva>(_context);

        public IBaseRepository<Horario> HorarioRepository =>
            _horarioRepository ??=
                new BaseRepository<Horario>(_context);

        public IBaseRepository<EstadoReserva> EstadoReservaRepository =>
            _estadoReservaRepository ??=
                new BaseRepository<EstadoReserva>(_context);

        public IBaseRepository<Rol> RolRepository =>
            _rolRepository ??=
                new BaseRepository<Rol>(_context);

        public IBaseRepository<TipoCancha> TipoCanchaRepository =>
            _tipoCanchaRepository ??=
                new BaseRepository<TipoCancha>(_context);

        public IBaseRepository<BloqueoCancha> BloqueoCanchaRepository =>
            _bloqueoCanchaRepository ??=
                new BaseRepository<BloqueoCancha>(_context);

        public IReportesRepository ReportesRepository =>
            _reportesRepository;

        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            if (_efTransaction == null)
            {
                _efTransaction =
                    await _context.Database.BeginTransactionAsync();

                var conn = _context.Database.GetDbConnection();

                var tx = _efTransaction.GetDbTransaction();

                _dapper.SetAmbientConnection(conn, tx);
            }
        }

        public async Task CommitAsync()
        {
            try
            {
                await _context.SaveChangesAsync();

                if (_efTransaction != null)
                {
                    await _efTransaction.CommitAsync();

                    _efTransaction.Dispose();

                    _efTransaction = null;
                }
            }
            finally
            {
                _dapper.ClearAmbientConnection();
            }
        }

        public async Task RollbackAsync()
        {
            if (_efTransaction != null)
            {
                await _efTransaction.RollbackAsync();

                _efTransaction.Dispose();

                _efTransaction = null;
            }

            _dapper.ClearAmbientConnection();
        }

        public IDbConnection? GetDbConnection()
        {
            return _context.Database.GetDbConnection();
        }

        public IDbTransaction? GetDbTransaction()
        {
            return _efTransaction?.GetDbTransaction();
        }

        public void Dispose()
        {
            if (_context != null)
            {
                _efTransaction?.Dispose();

                _context.Dispose();
            }
        }
    }
}

