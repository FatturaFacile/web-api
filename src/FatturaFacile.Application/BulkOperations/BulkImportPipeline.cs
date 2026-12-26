// <copyright file="BulkImportPipeline.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Builds what is needed to process the rows of an import.</summary>
/// <param name="adapters">The adapters.</param>
/// <param name="quality">The quality rules of the tenant.</param>
public sealed class BulkImportPipeline(BulkRecordAdapters adapters, BulkQualityRules quality)
{
    /// <summary>Marks the rows that match a record or an earlier row.</summary>
    /// <param name="index">The duplicate index.</param>
    /// <param name="rows">The rows.</param>
    public static void MarkDuplicates(BulkImportIndex? index, IEnumerable<BulkRow> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        if (index is null)
        {
            return;
        }

        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in rows.Where(r => !r.HasErrors))
        {
            var signature = index.Signature(row.Effective());
            var repeated = signature is not null && !seen.Add(signature);
            row.DuplicateOf = index.Find(signature) ?? (repeated ? Guid.Empty : null);
        }
    }

    /// <summary>Picks the values an update writes.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="values">The parsed values.</param>
    /// <param name="updateMode">The update mode.</param>
    /// <returns>The values.</returns>
    public static IReadOnlyDictionary<string, string?> UpdateValues(BulkEntityDefinition entity, IReadOnlyDictionary<string, string?> values, string updateMode)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(values);
        var overwrite = string.Equals(updateMode, BulkValueNames.Overwrite, StringComparison.Ordinal);

        // Required fields and fields with a default are never emptied.
        var kept = entity.Fields.Where(f => f.Required || f.Default is not null).Select(f => f.Column).ToHashSet(StringComparer.Ordinal);
        return values.Where(p => p.Value is not null || (overwrite && !kept.Contains(p.Key)))
            .ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal);
    }

    /// <summary>Gets the adapter of an entity.</summary>
    /// <param name="entity">The entity key.</param>
    /// <returns>The adapter.</returns>
    public IBulkRecordAdapter Adapter(string entity) => adapters.For(entity);

    /// <summary>Builds the row processor with the lookups preloaded.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="headers">The file headers.</param>
    /// <param name="options">The options.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The processor.</returns>
    public Task<BulkRowProcessor> ProcessorAsync(BulkEntityDefinition entity, IReadOnlyList<string> headers, BulkImportOptions options, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(options);
        return ProcessorCoreAsync(entity, headers, options, cancellationToken);
    }

    private async Task<BulkRowProcessor> ProcessorCoreAsync(BulkEntityDefinition entity, IReadOnlyList<string> headers, BulkImportOptions options, CancellationToken cancellationToken)
    {
        var lookups = new Dictionary<string, IReadOnlyDictionary<string, Guid>>(StringComparer.Ordinal);
        foreach (var source in entity.Fields.Where(f => f.LookupEntity is not null).Select(f => f.LookupEntity!).Distinct(StringComparer.Ordinal))
        {
            lookups[source] = await adapters.For(source).LookupAsync(cancellationToken).ConfigureAwait(false);
        }

        var rules = await quality.ForAsync(entity, cancellationToken).ConfigureAwait(false);
        return new BulkRowProcessor(entity, headers, options.Mapping, options.Normalizations, lookups, rules);
    }
}
