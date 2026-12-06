// <copyright file="IRepository{TEntity}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Repositories;

/// <summary>
/// Generic repository of an entity. Reads honor the tenant, company and soft-delete query filters of the persistence
/// layer; writes are tracked and flushed by <see cref="IUnitOfWork.SaveChangesAsync(CancellationToken)"/>.
/// </summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
public interface IRepository<TEntity>
    where TEntity : class, IEntity
{
    /// <summary>
    /// Gets a composable, filtered query over the entity for projections and grids. The query is not tracked.
    /// </summary>
    /// <returns>The query.</returns>
    public IQueryable<TEntity> Query();

    /// <summary>
    /// Finds an entity by its identifier.
    /// </summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked entity, or <see langword="null"/> when it does not exist or is not visible.</returns>
    public Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the entities that match a predicate.
    /// </summary>
    /// <param name="predicate">The filter, or <see langword="null"/> for every visible entity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching entities, not tracked.</returns>
    public Task<IReadOnlyList<TEntity>> ListAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Determines whether any visible entity matches a predicate.
    /// </summary>
    /// <param name="predicate">The filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when at least one entity matches.</returns>
    public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Counts the visible entities that match a predicate.
    /// </summary>
    /// <param name="predicate">The filter, or <see langword="null"/> for every visible entity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of matching entities.</returns>
    public Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Starts tracking a new entity; it is inserted on the next save.
    /// </summary>
    /// <param name="entity">The entity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the entity is tracked.</returns>
    public Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Marks an entity as modified; it is updated on the next save.
    /// </summary>
    /// <param name="entity">The entity.</param>
    public void Update(TEntity entity);

    /// <summary>
    /// Marks an entity as deleted; soft-deletable entities are stamped instead of removed on the next save.
    /// </summary>
    /// <param name="entity">The entity.</param>
    public void Remove(TEntity entity);
}
