using Microsoft.EntityFrameworkCore.Storage;
using Datasources.Models;
using Datasources.Contexts;

namespace Repositories.Api
{
    public interface IUnitOfWork : IDisposable
    {
        IPersonRepository Persons { get; }
        
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }

    public class UnitOfWork : IUnitOfWork
    {
        private readonly DbContextHistory _context;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(DbContextHistory context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            Persons = new PersonRepository(_context);
        }

        public IPersonRepository Persons { get; }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}
