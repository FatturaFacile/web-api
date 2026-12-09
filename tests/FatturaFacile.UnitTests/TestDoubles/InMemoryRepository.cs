// <copyright file="InMemoryRepository.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// A list-backed repository that evaluates the predicates of the handlers with LINQ to Objects.
/// </summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
/// <param name="entities">The initial content.</param>
public sealed class InMemoryRepository<TEntity>(params IEnumerable<TEntity> entities) : IRepository<TEntity>
    where TEntity : class, IEntity
{
    public IList<TEntity> Items { get; } = [.. entities];

    public IList<TEntity> Added { get; } = [];

    public IList<TEntity> Updated { get; } = [];

    public IQueryable<TEntity> Query() => Items.AsQueryable();

    public Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(Items.FirstOrDefault(e => e.Id == id));

    public Task<IReadOnlyList<TEntity>> ListAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<TEntity> result = predicate is null ? [.. Items] : [.. Items.AsQueryable().Where(predicate)];
        return Task.FromResult(result);
    }

    public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default) =>
        Task.FromResult(Items.AsQueryable().Any(predicate));

    public Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken cancellationToken = default) =>
        Task.FromResult(predicate is null ? Items.Count : Items.AsQueryable().Count(predicate));

    public Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        Items.Add(entity);
        Added.Add(entity);
        return Task.CompletedTask;
    }

    public void Update(TEntity entity) => Updated.Add(entity);

    public void Remove(TEntity entity) => Items.Remove(entity);
}
