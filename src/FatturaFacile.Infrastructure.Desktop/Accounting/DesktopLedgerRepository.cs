// <copyright file="DesktopLedgerRepository.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Accounting;

/// <summary>
/// The repository of the module ledger entities on the offline desktop database: the same contract the web application has
/// (<see cref="IRepository{TEntity}"/>), over the desktop context. Queries are not tracked; the entities a posting changes are
/// loaded by identifier.
/// </summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
/// <param name="context">The desktop database context.</param>
public sealed class DesktopLedgerRepository<TEntity>(FatturaFacileDbContext context) : IRepository<TEntity>
    where TEntity : class, IEntity
{
    private DbSet<TEntity> Set => context.Set<TEntity>();

    /// <inheritdoc/>
    public IQueryable<TEntity> Query() => Set.AsNoTracking();

    /// <inheritdoc/>
    public Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Set.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<TEntity>> ListAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        var query = Set.AsNoTracking();
        if (predicate is not null)
        {
            query = query.Where(predicate);
        }

        var rows = await query.ToListAsync(cancellationToken).ConfigureAwait(false);
        return rows.AsReadOnly();
    }

    /// <inheritdoc/>
    public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return Set.AnyAsync(predicate, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken cancellationToken = default) =>
        predicate is null ? Set.CountAsync(cancellationToken) : Set.CountAsync(predicate, cancellationToken);

    /// <inheritdoc/>
    public Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return Set.AddAsync(entity, cancellationToken).AsTask();
    }

    /// <inheritdoc/>
    public void Update(TEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _ = Set.Update(entity);
    }

    /// <inheritdoc/>
    public void Remove(TEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _ = Set.Remove(entity);
    }
}
