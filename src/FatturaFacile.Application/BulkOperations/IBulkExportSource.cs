// <copyright file="IBulkExportSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Reads the records of one exportable entity.</summary>
public interface IBulkExportSource
{
    /// <summary>Gets the entity keys served.</summary>
    public IReadOnlyList<string> Entities { get; }

    /// <summary>Lists the records the tenant owns and the caller may see.</summary>
    /// <param name="entity">The entity key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The records.</returns>
    public Task<IReadOnlyList<BulkRecord>> ListAsync(string entity, CancellationToken cancellationToken);
}
