// <copyright file="IReferenceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Infrastructure.Persistence;

namespace FatturaFacile.Infrastructure.BulkOperations;

/// <summary>Finds and moves references held by one stored type.</summary>
public interface IReferenceQuery
{
    /// <summary>Finds which ids a property holds.</summary>
    /// <param name="context">The context.</param>
    /// <param name="property">The property name.</param>
    /// <param name="ids">The ids looked for.</param>
    /// <param name="excludeSelf">Whether rows with one of those ids are ignored.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The referenced ids.</returns>
    public Task<IReadOnlyList<Guid>> FindAsync(ApplicationDbContext context, string property, IReadOnlyList<Guid> ids, bool excludeSelf, CancellationToken cancellationToken);

    /// <summary>Counts the rows of the tenant that hold one of the ids.</summary>
    /// <param name="context">The context.</param>
    /// <param name="column">The referencing property.</param>
    /// <param name="ids">The ids looked for.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of rows.</returns>
    public Task<int> CountAsync(ApplicationDbContext context, ReferenceColumn column, IReadOnlyList<Guid> ids, CancellationToken cancellationToken);

    /// <summary>Moves the references of the tenant to another record.</summary>
    /// <param name="context">The context.</param>
    /// <param name="column">The referencing property.</param>
    /// <param name="ids">The ids left behind.</param>
    /// <param name="replacement">The record taking over.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of rows changed.</returns>
    public Task<int> RepointAsync(ApplicationDbContext context, ReferenceColumn column, IReadOnlyList<Guid> ids, Guid replacement, CancellationToken cancellationToken);
}
