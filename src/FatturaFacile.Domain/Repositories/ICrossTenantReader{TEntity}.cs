// <copyright file="ICrossTenantReader{TEntity}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Repositories;

/// <summary>
/// The explicit, read-only way to look at the rows of every tenant (Laravel "withoutGlobalScopes"), for the code that has
/// to find out which tenant a call belongs to, or that runs for a tenant other than the active one. Only the tenant query
/// filter is lifted: the soft-delete and company filters still apply.
/// </summary>
/// <remarks>
/// Nothing else limits the rows, so the predicate must do it: by an unguessable secret (token hash, webhook slug) or by a
/// tenant identifier the caller is entitled to. <see cref="IRepository{TEntity}"/> stays tenant filtered everywhere, also
/// inside a global (system) scope, which only concerns writes.
/// </remarks>
/// <typeparam name="TEntity">The tenant entity.</typeparam>
public interface ICrossTenantReader<TEntity>
    where TEntity : class, IEntity, ITenantEntity
{
    /// <summary>
    /// Lists the entities of any tenant that match a predicate.
    /// </summary>
    /// <param name="predicate">The filter; it is the only isolation of the call.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching entities, not tracked.</returns>
    public Task<IReadOnlyList<TEntity>> ListAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Counts the entities of any tenant that match a predicate.
    /// </summary>
    /// <param name="predicate">The filter; it is the only isolation of the call.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of matching entities.</returns>
    public Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);
}
