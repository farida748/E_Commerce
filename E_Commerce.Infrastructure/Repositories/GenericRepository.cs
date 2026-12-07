using E_Commerce.Application.Common;
using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Data;
using E_Commerce.Infrastructure.Specifications;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Infrastructure.Repositories
{
    internal class GenericRepository<TEntity, TKey>(StoreDbContext dbContext) : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public void Add(TEntity entity) => dbContext.Set<TEntity>().Add(entity);

        public async Task<int> CountAsync(ISpecifications<TEntity, TKey> specifications, CancellationToken ct = default)
        {
           return await SpecificationEvaluator.GetQuery(dbContext.Set<TEntity>().AsQueryable(), specifications).CountAsync(ct);
        }

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().ToListAsync(ct);
        }

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> specifications, CancellationToken ct = default)
        {
            var query = SpecificationEvaluator.GetQuery(dbContext.Set<TEntity>().AsQueryable(), specifications);
            return await query.ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default)
          =>  await dbContext.Set<TEntity>().FindAsync( id , ct);

        public Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> specifications, CancellationToken ct = default)
        {
           var query = SpecificationEvaluator.GetQuery(dbContext.Set<TEntity>().AsQueryable(), specifications);
            return query.FirstOrDefaultAsync(ct);
        }

        public void Remove(TEntity entity) => dbContext.Set<TEntity>().Remove(entity);


        public void Update(TEntity entity) => dbContext.Set<TEntity>().Update(entity);

    }
}
