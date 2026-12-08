using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Infrastructure.Specification
{
    public static class SpecificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> inputQuery, ISpecification<TEntity, TKey> spec) where TEntity : BaseEntity<TKey>
        {
            var query = inputQuery;

            foreach (var includeExpression in spec.IncludeExpressions)
            {
                query = query.Include(includeExpression);
            }

            if (spec.Criteria != null)
            {
                query = query.Where(spec.Criteria);
            }

            // Sort by Id as well, so rows with the same value (e.g. same price)
            // always come back in the same order.
            if (spec.OrderBy != null)
            {
                query = query.OrderBy(spec.OrderBy).ThenBy(e => e.Id);
            }
            else if (spec.OrderByDesc != null)
            {
                query = query.OrderByDescending(spec.OrderByDesc).ThenBy(e => e.Id);
            }

            if (spec.IsPagingEnabled)
            {
                query = query.Skip(spec.Skip).Take(spec.Take);
            }

            return query;
        }
    }
}
