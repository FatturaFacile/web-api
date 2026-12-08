// <copyright file="EfCrossTenantReader{TEntity}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core implementation of <see cref="ICrossTenantReader{TEntity}"/>: it ignores the "Tenant" query filter and no other.
/// </summary>
/// <typeparam name="TEntity">The tenant entity.</typeparam>
/// <param name="context">The context.</param>
public sealed class EfCrossTenantReader<TEntity>(ApplicationDbContext context) : ICrossTenantReader<TEntity>
    where TEntity : class, IEntity, ITenantEntity
{
    private IQueryable<TEntity> AcrossTenants => context.Set<TEntity>().IgnoreQueryFilters([QueryFilterNames.Tenant]).AsNoTracking();

    /// <inheritdoc/>
    public Task<IReadOnlyList<TEntity>> ListAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return ListCoreAsync(predicate, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return AcrossTenants.CountAsync(predicate, cancellationToken);
    }

    private async Task<IReadOnlyList<TEntity>> ListCoreAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken)
    {
        var rows = await AcrossTenants.Where(predicate).ToListAsync(cancellationToken).ConfigureAwait(false);
        return rows.AsReadOnly();
    }
}
