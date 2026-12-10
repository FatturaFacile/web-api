// <copyright file="TenantRowOrdering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;

namespace FatturaFacile.Infrastructure.TenantBackups;

/// <summary>
/// Orders the rows of a table that points to itself (a tree of rows) so that a parent is inserted before its children.
/// </summary>
public static class TenantRowOrdering
{
    /// <summary>Orders the rows of a table by their parent.</summary>
    /// <param name="table">The table of the archive.</param>
    /// <param name="reference">The foreign key of the table to itself.</param>
    /// <returns>The rows, parents first; rows whose parent is not in the archive come first, and a cycle keeps its order.</returns>
    public static IReadOnlyList<JsonElement> OrderBySelfReference(TenantArchiveTable table, TenantSelfReference reference)
    {
        ArgumentNullException.ThrowIfNull(table);
        ArgumentNullException.ThrowIfNull(reference);
        var columns = table.Columns.ToList();
        var parentIndex = columns.IndexOf(reference.Column);
        var keyIndex = columns.IndexOf(reference.PrincipalColumn);
        if (parentIndex < 0 || keyIndex < 0)
        {
            return [.. table.Rows];
        }

        var present = table.Rows.Select(row => Key(ArchiveValueCodec.Read(row[keyIndex]))).Where(k => k is not null).ToHashSet(StringComparer.Ordinal);
        var known = new HashSet<string?>(StringComparer.Ordinal);
        var ordered = new List<JsonElement>(table.Rows.Count);
        var pending = table.Rows.ToList();
        while (pending.Count > 0)
        {
            var ready = pending.Where(row =>
            {
                var parent = Key(ArchiveValueCodec.Read(row[parentIndex]));
                return parent is null || !present.Contains(parent) || known.Contains(parent);
            }).ToList();
            if (ready.Count == 0)
            {
                ordered.AddRange(pending);
                break;
            }

            foreach (var row in ready)
            {
                ordered.Add(row);
                _ = known.Add(Key(ArchiveValueCodec.Read(row[keyIndex])));
            }

            pending = [.. pending.Except(ready)];
        }

        return ordered;
    }

    private static string? Key(object value) => value is DBNull ? null : Convert.ToString(value, CultureInfo.InvariantCulture)?.ToUpperInvariant();
}
