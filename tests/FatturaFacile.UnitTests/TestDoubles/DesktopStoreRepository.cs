// <copyright file="DesktopStoreRepository.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Domain.Common;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// An in-memory repository of the desktop unit of work (<see cref="IRepository{T}"/> of the Common interfaces).
/// </summary>
/// <typeparam name="T">The entity type.</typeparam>
public sealed class DesktopStoreRepository<T> : IRepository<T>
    where T : class, IBaseEntity
{
    /// <summary>
    /// Gets the stored entities.
    /// </summary>
    public IList<T> Items { get; } = [];

    /// <inheritdoc/>
    public IQueryable<T> Query() => Items.AsQueryable();

    /// <inheritdoc/>
    public Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(Items.FirstOrDefault(e => e.Id == id));

    /// <inheritdoc/>
    public Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return Task.FromResult<IReadOnlyList<T>>([.. Items.Where(predicate.Compile())]);
    }

    /// <inheritdoc/>
    public Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        Items.Add(entity);
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public void Update(T entity)
    {
        // The entities are reference objects: an update needs no action.
    }

    /// <inheritdoc/>
    public void Delete(T entity) => _ = Items.Remove(entity);
}
