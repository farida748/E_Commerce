using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Specifications
{
    internal static class SpecificationEvaluator
    {
        public static IQueryable<TEntity> GetQuery<TEntity, TKey>(IQueryable<TEntity> inputQuery, ISpecifications<TEntity, TKey> specifications) where TEntity :BaseEntity<TKey>
        {
            var query = inputQuery;
            if(specifications.Criteria != null)
            {
                query = query.Where(specifications.Criteria);
            }   

            if (specifications.IncludeExpressions != null && specifications.IncludeExpressions.Any())
            {
                foreach (var includeExpression in specifications.IncludeExpressions)
                {
                    query = query.Include(includeExpression);
                }
            }
            
           if(specifications.OrderBy != null)
            {
                query = query.OrderBy(specifications.OrderBy);
            }
            else if (specifications.OrderByDescending != null)
            {
                query = query.OrderByDescending(specifications.OrderByDescending);
            }
           if(specifications.IsPagingEnabled)
            {
                query = query.Skip(specifications.Skip).Take(specifications.Take);
            }
            return query;
        }
    }
}
