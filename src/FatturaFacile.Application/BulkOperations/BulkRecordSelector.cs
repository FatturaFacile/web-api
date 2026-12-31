// <copyright file="BulkRecordSelector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Selects records by id, exact-match filter and free text search.</summary>
/// <param name="adapters">The record sources.</param>
/// <param name="texts">The texts.</param>
public sealed class BulkRecordSelector(BulkRecordAdapters adapters, BulkTexts texts)
{
    private static readonly BulkFieldType[] Searchable = [BulkFieldType.Text, BulkFieldType.Email, BulkFieldType.Vat, BulkFieldType.FiscalCode, BulkFieldType.Phone];

    /// <summary>Tells whether the input narrows the records at all.</summary>
    /// <param name="input">The input.</param>
    /// <returns>The answer.</returns>
    public static bool Narrows(BulkSelectionInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return input.Ids is { Count: > 0 }
            || input.Filters?.Values.Any(v => BulkJsonValues.Text(v) is not null) == true
            || !string.IsNullOrWhiteSpace(input.Search);
    }

    /// <summary>Lists the matching records.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="input">The input.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The records.</returns>
    public Task<IReadOnlyList<BulkRecord>> SelectAsync(BulkEntityDefinition entity, BulkSelectionInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(input);
        return SelectCoreAsync(entity, input, cancellationToken);
    }

    private static bool Same(BulkField field, string? stored, string wanted)
    {
        // Flags accept the words of an import file; texts and choices ignore case.
        var expected = field.Type == BulkFieldType.Flag ? BulkValueParser.Parse(field, wanted).Value ?? "false" : wanted;
        return field.Type is BulkFieldType.Number or BulkFieldType.WholeNumber
            ? decimal.TryParse(stored, NumberStyles.Number, CultureInfo.InvariantCulture, out var left) && left == BulkValueParser.ParseNumber(wanted)
            : string.Equals(stored, expected, StringComparison.OrdinalIgnoreCase);
    }

    private async Task<IReadOnlyList<BulkRecord>> SelectCoreAsync(BulkEntityDefinition entity, BulkSelectionInput input, CancellationToken cancellationToken)
    {
        IEnumerable<BulkRecord> records = await adapters.Source(entity.Key).ListAsync(entity.Key, cancellationToken).ConfigureAwait(false);
        if (input.Ids is { Count: > 0 } ids)
        {
            var wanted = ids.Select(i => Guid.TryParse(i, out var id) ? id : Guid.Empty).ToHashSet();
            records = records.Where(r => wanted.Contains(r.Id));
        }

        foreach (var (name, raw) in input.Filters ?? new Dictionary<string, System.Text.Json.JsonElement>(StringComparer.Ordinal))
        {
            records = await FilterAsync(entity, records, name, BulkJsonValues.Text(raw), cancellationToken).ConfigureAwait(false);
        }

        if (!string.IsNullOrWhiteSpace(input.Search))
        {
            var term = input.Search.Trim();
            var columns = entity.Fields.Where(f => Searchable.Contains(f.Type)).Select(f => f.Column).ToList();
            records = records.Where(r => columns.Exists(c => r.Values.GetValueOrDefault(c)?.Contains(term, StringComparison.OrdinalIgnoreCase) == true));
        }

        return [.. records];
    }

    private async Task<IEnumerable<BulkRecord>> FilterAsync(BulkEntityDefinition entity, IEnumerable<BulkRecord> records, string name, string? wanted, CancellationToken cancellationToken)
    {
        if (entity.Field(name) is not { Filterable: true } field)
        {
            throw await texts.RejectionAsync("filters", "unknown_field", cancellationToken, new Dictionary<string, string>(StringComparer.Ordinal) { ["field"] = name }).ConfigureAwait(false);
        }

        if (wanted is null)
        {
            return records;
        }

        if (field.LookupEntity is not { } source)
        {
            return records.Where(r => Same(field, r.Values.GetValueOrDefault(field.Column), wanted));
        }

        var lookup = await adapters.For(source).LookupAsync(cancellationToken).ConfigureAwait(false);
        var id = lookup.TryGetValue(wanted.ToUpperInvariant(), out var found) ? found.ToString("D") : null;
        return records.Where(r => id is not null && string.Equals(r.Values.GetValueOrDefault(field.Column), id, StringComparison.OrdinalIgnoreCase));
    }
}
