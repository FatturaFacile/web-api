// <copyright file="TrackedEntities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Common;

/// <summary>
/// Loads entities as tracked instances. Repository lists are not tracked, so a flow that changes the same rows more than once
/// (or reads them again after saving) loads them by identifier to work on one instance of each.
/// </summary>
public static class TrackedEntities
{
    /// <summary>
    /// Loads the entities with the given identifiers (the unknown ones are skipped).
    /// </summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    /// <param name="repository">The repository.</param>
    /// <param name="ids">The identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked entities, in the order of the identifiers.</returns>
    public static Task<IReadOnlyList<TEntity>> LoadAsync<TEntity>(IRepository<TEntity> repository, IEnumerable<Guid> ids, CancellationToken cancellationToken)
        where TEntity : class, IEntity
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(ids);
        return LoadCoreAsync(repository, [.. ids.Distinct()], cancellationToken);
    }

    private static async Task<IReadOnlyList<TEntity>> LoadCoreAsync<TEntity>(IRepository<TEntity> repository, List<Guid> ids, CancellationToken cancellationToken)
        where TEntity : class, IEntity
    {
        var rows = new List<TEntity>(ids.Count);
        foreach (var id in ids)
        {
            if (await repository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { } row)
            {
                rows.Add(row);
            }
        }

        return rows;
    }
}
