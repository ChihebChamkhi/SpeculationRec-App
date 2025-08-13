using System;
using System.Collections;
using System.Threading.Tasks;
using SystemRec.Core.Interfaces;
using SystemRec.Infrastructure.Persistence.Context;

namespace SystemRec.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly SystemRecDbContext _context;
        private Hashtable _repositories = new();

        public UnitOfWork(SystemRecDbContext context)
        {
            _context = context;
        }

        public IRepository<TEntity> Repository<TEntity>() where TEntity : class
        {
            var type = typeof(TEntity).Name;

            if (!_repositories.ContainsKey(type))
            {
                var repositoryType = typeof(GenericRepository<>);
                var repositoryInstance = Activator.CreateInstance(repositoryType.MakeGenericType(typeof(TEntity)), _context);
                _repositories.Add(type, repositoryInstance);
            }

            return (IRepository<TEntity>)_repositories[type]!;
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
