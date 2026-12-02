using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Common;
using ECommerce.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Infrastructure.Repositories
{
    internal class UnitOfWork(StoreDbContext dbContext) : IUnitOfWork
    {
        private readonly Dictionary<string, object> _repositories = new();
        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            var type = typeof(TEntity);
            
            if(_repositories.TryGetValue(type.Name, out var repository))
            {
                return (IGenericRepository<TEntity, TKey>)repository;
            }
            else
            {
                var newRepository = new GenericRepository<TEntity, TKey>(dbContext);
                _repositories[type.Name] = newRepository;
                return newRepository;
            }
        }

        public Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return dbContext.SaveChangesAsync(ct);
        }
    }
}
