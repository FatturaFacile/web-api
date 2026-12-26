// <copyright file="BulkImportIndex.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The duplicate index of an import: the existing records and the rows already created.</summary>
public sealed class BulkImportIndex
{
    private readonly IBulkRecordAdapter _adapter;
    private readonly IReadOnlyList<string> _columns;
    private readonly Dictionary<string, Guid> _ids = [with(StringComparer.Ordinal)];

    private BulkImportIndex(IBulkRecordAdapter adapter, IReadOnlyList<string> columns)
    {
        _adapter = adapter;
        _columns = columns;
    }

    /// <summary>Builds the index; null without a duplicate key.</summary>
    /// <param name="adapter">The adapter.</param>
    /// <param name="entity">The entity.</param>
    /// <param name="dedupeKey">The duplicate key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The index.</returns>
    public static Task<BulkImportIndex?> BuildAsync(IBulkRecordAdapter adapter, BulkEntityDefinition entity, string? dedupeKey, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(adapter);
        ArgumentNullException.ThrowIfNull(entity);
        return BuildCoreAsync(adapter, entity, dedupeKey, cancellationToken);
    }

    /// <summary>Gets the values that identify duplicates, or null when one is missing.</summary>
    /// <param name="values">The values by column.</param>
    /// <returns>The signature.</returns>
    public string? Signature(IReadOnlyDictionary<string, string?> values)
    {
        var parts = _columns.Select(c => _adapter.Canonical(c, values?.GetValueOrDefault(c))?.ToUpperInvariant()).ToList();
        return parts.Contains(item: null) ? null : string.Join('\u001F', parts);
    }

    /// <summary>Finds the record with a signature.</summary>
    /// <param name="signature">The signature.</param>
    /// <returns>The id, or null.</returns>
    public Guid? Find(string? signature) => signature is not null && _ids.TryGetValue(signature, out var id) ? id : null;

    /// <summary>Remembers a record.</summary>
    /// <param name="signature">The signature.</param>
    /// <param name="id">The record.</param>
    public void Add(string? signature, Guid id)
    {
        if (signature is not null)
        {
            _ = _ids.TryAdd(signature, id);
        }
    }

    private static async Task<BulkImportIndex?> BuildCoreAsync(IBulkRecordAdapter adapter, BulkEntityDefinition entity, string? dedupeKey, CancellationToken cancellationToken)
    {
        if (dedupeKey is null)
        {
            return null;
        }

        var index = new BulkImportIndex(adapter, [.. entity.DedupeKeys[dedupeKey].Select(name => entity.Field(name)!.Column)]);
        foreach (var record in await adapter.ListAsync(entity.Key, cancellationToken).ConfigureAwait(false))
        {
            if (index.Signature(record.Values) is { } signature)
            {
                _ = index._ids.TryAdd(signature, record.Id);
            }
        }

        return index;
    }
}
