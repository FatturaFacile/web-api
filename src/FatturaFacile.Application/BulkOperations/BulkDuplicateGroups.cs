// <copyright file="BulkDuplicateGroups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Groups records that share the values of a duplicate key.</summary>
public static class BulkDuplicateGroups
{
    /// <summary>Finds the groups of two or more records, largest first.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="keyCode">The duplicate key.</param>
    /// <param name="records">The records.</param>
    /// <returns>The key values and records of each group.</returns>
    public static IReadOnlyList<(string Value, IReadOnlyList<BulkRecord> Records)> Find(BulkEntityDefinition entity, string keyCode, IReadOnlyList<BulkRecord> records)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(records);
        var columns = entity.DedupeKeys[keyCode].Select(name => entity.Field(name)!.Column).ToArray();
        var keyed = records
            .Select(r => (Parts: Array.ConvertAll(columns, c => r.Values.GetValueOrDefault(c)?.Trim()), Record: r))
            .Where(r => Array.TrueForAll(r.Parts, p => !string.IsNullOrEmpty(p)));
        var groups = keyed
            .GroupBy(r => string.Join(" / ", r.Parts).ToUpperInvariant(), r => r.Record, StringComparer.Ordinal)
            .Where(g => g.Skip(1).Any())
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key, StringComparer.Ordinal)
            .Select(g => (g.Key, (IReadOnlyList<BulkRecord>)[.. g.OrderBy(r => r.Id)]));
        return [.. groups];
    }
}
