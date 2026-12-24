// <copyright file="FakeRepository.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Payroll;

/// <summary>An in-memory repository for the payroll store tests.</summary>
/// <typeparam name="T">The entity type.</typeparam>
internal sealed class FakeRepository<T> : IRepository<T>
    where T : class, IEntity
{
    /// <summary>Gets the stored rows.</summary>
    public List<T> Rows { get; } = [];

    public IQueryable<T> Query() => Rows.AsQueryable();

    public Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(Rows.FirstOrDefault(r => r.Id == id));

    public Task<IReadOnlyList<T>> ListAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<T>>([.. Rows.Where(predicate?.Compile() ?? (_ => true))]);

    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default) =>
        Task.FromResult(Rows.Any(predicate.Compile()));

    public Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default) =>
        Task.FromResult(Rows.Count(predicate?.Compile() ?? (_ => true)));

    public Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        Rows.Add(entity);
        return Task.CompletedTask;
    }

    public void Update(T entity)
    {
        // The rows are the tracked instances.
    }

    public void Remove(T entity) => Rows.Remove(entity);
}
