// <copyright file="ReferenceQuery{TEntity}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.BulkOperations;

/// <summary>The query of one table.</summary>
/// <typeparam name="TEntity">The entity of the table.</typeparam>
public sealed class ReferenceQuery<TEntity> : IReferenceQuery
    where TEntity : class
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<Guid>> FindAsync(ApplicationDbContext context, string property, IReadOnlyList<Guid> ids, bool excludeSelf, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(ids);
        return QueryAsync(context, property, ids, excludeSelf, cancellationToken);
    }

    private static async Task<IReadOnlyList<Guid>> QueryAsync(ApplicationDbContext context, string property, IReadOnlyList<Guid> ids, bool excludeSelf, CancellationToken cancellationToken)
    {
        IQueryable<TEntity> source = context.Set<TEntity>();
        if (excludeSelf)
        {
            source = source.Where(e => !ids.Contains(EF.Property<Guid>(e, "Id")));
        }

        return await source
            .Select(e => EF.Property<Guid?>(e, property))
            .Where(v => v != null && ids.Contains(v.Value))
            .Select(v => v!.Value)
            .Distinct()
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }
}
