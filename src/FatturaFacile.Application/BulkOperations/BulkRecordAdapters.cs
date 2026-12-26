// <copyright file="BulkRecordAdapters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Finds the adapter of an entity.</summary>
/// <param name="adapters">Every adapter.</param>
/// <param name="readOnlySources">The sources of the entities that cannot be written.</param>
public sealed class BulkRecordAdapters(IEnumerable<IBulkRecordAdapter> adapters, IEnumerable<IBulkExportSource> readOnlySources)
{
    /// <summary>Gets the adapter of an importable entity.</summary>
    /// <param name="entity">The entity key.</param>
    /// <returns>The adapter.</returns>
    public IBulkRecordAdapter For(string entity) => adapters.First(a => a.Entities.Contains(entity, StringComparer.Ordinal));

    /// <summary>Gets the reader of an entity.</summary>
    /// <param name="entity">The entity key.</param>
    /// <returns>The reader.</returns>
    public IBulkExportSource Source(string entity) =>
        readOnlySources.FirstOrDefault(s => s.Entities.Contains(entity, StringComparer.Ordinal)) ?? For(entity);
}
