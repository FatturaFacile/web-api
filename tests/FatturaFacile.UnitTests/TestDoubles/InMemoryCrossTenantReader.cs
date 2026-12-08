// <copyright file="InMemoryCrossTenantReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The cross-tenant reader over the content of a repository double. Like that double it knows no tenant filter, so the
/// difference between the two reads is proven only by the integration tests on a real context.
/// </summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
/// <param name="repository">The repository double.</param>
public sealed class InMemoryCrossTenantReader<TEntity>(IRepository<TEntity> repository) : ICrossTenantReader<TEntity>
    where TEntity : class, IEntity, ITenantEntity
{
    public Task<IReadOnlyList<TEntity>> ListAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default) =>
        repository.ListAsync(predicate, cancellationToken);

    public Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default) =>
        repository.CountAsync(predicate, cancellationToken);
}
