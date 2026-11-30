using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Infrastructure.Repositories
{
    internal class UnitOfWork(StoreDbContext dbContext) : IUnitOfWork
    {
        public readonly Dictionary<Type, object> repositories = [];
        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            if (repositories.TryGetValue(typeof(TEntity), out object? repository))
            {
                return (IGenericRepository<TEntity, TKey>)repository;
            }
            else
            {
                var newRepository = new GenericRepository<TEntity, TKey>(dbContext);
                repositories[typeof(TEntity)] = newRepository;
                return newRepository;
            }
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        
           =>  await dbContext.SaveChangesAsync(ct);
     
    }
}
