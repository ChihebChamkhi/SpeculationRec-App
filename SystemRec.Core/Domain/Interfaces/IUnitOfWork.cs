using System;
using System.Threading.Tasks;

namespace SystemRec.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<TEntity> Repository<TEntity>() where TEntity : class;
        Task<int> SaveAsync();
    }
}

