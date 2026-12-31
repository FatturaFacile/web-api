// <copyright file="IBulkRecordAdapter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Reads and writes the records of one importable entity.</summary>
public interface IBulkRecordAdapter : IBulkExportSource
{
    /// <summary>Gets the stored entity type.</summary>
    public Type RecordType { get; }

    /// <summary>Gets the endings of the property names other rows point at these records with.</summary>
    public IReadOnlyList<string> ReferenceSuffixes { get; }

    /// <summary>Brings a value into the stored form, for comparison.</summary>
    /// <param name="column">The column.</param>
    /// <param name="value">The value.</param>
    /// <returns>The stored form.</returns>
    public string? Canonical(string column, string? value);

    /// <summary>Maps upper-cased labels to ids for lookup fields.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ids.</returns>
    public Task<IReadOnlyDictionary<string, Guid>> LookupAsync(CancellationToken cancellationToken);

    /// <summary>Maps ids to the label lookup fields show, global records included.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The labels.</returns>
    public Task<IReadOnlyDictionary<Guid, string>> LabelsAsync(CancellationToken cancellationToken);

    /// <summary>Adds a record; the caller saves.</summary>
    /// <param name="entity">The entity key.</param>
    /// <param name="values">The values by column.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The id.</returns>
    public Task<Guid> CreateAsync(string entity, IReadOnlyDictionary<string, string?> values, CancellationToken cancellationToken);

    /// <summary>Changes a record; the caller saves.</summary>
    /// <param name="entity">The entity key.</param>
    /// <param name="id">The record.</param>
    /// <param name="values">The values by column.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The change, or null when nothing differs or the record is gone.</returns>
    public Task<BulkChange?> UpdateAsync(string entity, Guid id, IReadOnlyDictionary<string, string?> values, CancellationToken cancellationToken);

    /// <summary>Removes a record; the caller saves.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RemoveAsync(Guid id, CancellationToken cancellationToken);
}
