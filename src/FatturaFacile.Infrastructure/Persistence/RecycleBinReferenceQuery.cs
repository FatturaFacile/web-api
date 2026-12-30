// <copyright file="RecycleBinReferenceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence;

/// <summary>Looks for rows of one entity type that point at a record, whatever filters would hide them.</summary>
public static class RecycleBinReferenceQuery
{
    /// <summary>Determines whether a row holds the identifier in a column.</summary>
    /// <typeparam name="TEntity">The dependent entity.</typeparam>
    /// <param name="context">The context.</param>
    /// <param name="property">The property that may hold the identifier.</param>
    /// <param name="required">Whether the property cannot be null.</param>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when a row holds it.</returns>
    public static Task<bool> AnyAsync<TEntity>(DbContext context, string property, bool required, Guid id, CancellationToken cancellationToken)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(context);
        var rows = context.Set<TEntity>().IgnoreQueryFilters();
        return required
            ? rows.AnyAsync(e => EF.Property<Guid>(e, property) == id, cancellationToken)
            : rows.AnyAsync(e => EF.Property<Guid?>(e, property) == id, cancellationToken);
    }
}
