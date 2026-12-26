// <copyright file="BulkRecordAdapters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Finds the adapter of an entity.</summary>
/// <param name="adapters">Every adapter.</param>
public sealed class BulkRecordAdapters(IEnumerable<IBulkRecordAdapter> adapters)
{
    /// <summary>Gets the adapter of an importable entity.</summary>
    /// <param name="entity">The entity key.</param>
    /// <returns>The adapter.</returns>
    public IBulkRecordAdapter For(string entity) => adapters.First(a => a.Entities.Contains(entity, StringComparer.Ordinal));
}
