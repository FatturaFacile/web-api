// <copyright file="IReferenceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Infrastructure.Persistence;

namespace FatturaFacile.Infrastructure.BulkOperations;

/// <summary>Finds the ids one table points at; the entity type is chosen at run time.</summary>
public interface IReferenceQuery
{
    /// <summary>Finds the referenced ids.</summary>
    /// <param name="context">The database context.</param>
    /// <param name="property">The property that holds the ids.</param>
    /// <param name="ids">The records.</param>
    /// <param name="excludeSelf">Whether rows that are among the records are ignored.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The referenced ids.</returns>
    public Task<IReadOnlyList<Guid>> FindAsync(ApplicationDbContext context, string property, IReadOnlyList<Guid> ids, bool excludeSelf, CancellationToken cancellationToken);
}
