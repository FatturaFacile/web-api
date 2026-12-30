// <copyright file="EfRepository{TEntity}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IRepository{TEntity}"/> over <see cref="ApplicationDbContext"/>; every read
/// goes through the query filters of the context.
/// </summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
/// <param name="context">The context.</param>
public sealed class EfRepository<TEntity>(ApplicationDbContext context) : IRepository<TEntity>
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

        // Reads are untracked: when the context already tracks another instance of the row, its values are replaced.
        // Without change detection: reading the local view would otherwise scan every tracked row on each update.
        var detect = context.ChangeTracker.AutoDetectChangesEnabled;
        context.ChangeTracker.AutoDetectChangesEnabled = false;
        var tracked = Set.Local.FindEntry(entity.Id);
        context.ChangeTracker.AutoDetectChangesEnabled = detect;

        // A row added and changed in the same unit of work stays an insert: marking it modified would update a missing row
        if (tracked is { State: EntityState.Added } && ReferenceEquals(tracked.Entity, entity))
        {
            return;
        }

        if (tracked is null || ReferenceEquals(tracked.Entity, entity))
        {
            _ = Set.Update(entity);
            return;
        }

        tracked.CurrentValues.SetValues(entity);
    }

    /// <inheritdoc/>
    public void Remove(TEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _ = Set.Remove(entity);
    }
}
