// <copyright file="PartnerReferenceKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterData;

/// <summary>Groups the referencing tables as the screens count them.</summary>
public static class PartnerReferenceKinds
{
    /// <summary>Totals the rows by kind.</summary>
    /// <param name="counts">The counts.</param>
    /// <returns>The totals.</returns>
    public static LinkedDocumentsDto Total(IEnumerable<PartnerReferenceCount> counts)
    {
        ArgumentNullException.ThrowIfNull(counts);
        var invoices = 0;
        var orders = 0;
        var ledger = 0;
        var other = 0;
        var persons = 0;
        var addresses = 0;
        foreach (var count in counts)
        {
            if (string.Equals(count.Table, "contact_persons", StringComparison.Ordinal))
            {
                persons += count.Count;
            }
            else if (string.Equals(count.Table, "contact_addresses", StringComparison.Ordinal))
            {
                addresses += count.Count;
            }
            else if (count.Table.Contains("invoice", StringComparison.OrdinalIgnoreCase))
            {
                invoices += count.Count;
            }
            else if (count.Table.Contains("order", StringComparison.OrdinalIgnoreCase))
            {
                orders += count.Count;
            }
            else if (count.Table.Contains("ledger", StringComparison.OrdinalIgnoreCase) || count.Table.Contains("journal", StringComparison.OrdinalIgnoreCase))
            {
                ledger += count.Count;
            }
            else
            {
                other += count.Count;
            }
        }

        return new LinkedDocumentsDto(invoices, orders, ledger, other, persons, addresses);
    }

    /// <summary>Sums rows per "table.column".</summary>
    /// <param name="counts">The counts.</param>
    /// <returns>The sums.</returns>
    public static IReadOnlyDictionary<string, int> ByColumn(IEnumerable<PartnerReferenceCount> counts)
    {
        ArgumentNullException.ThrowIfNull(counts);
        return counts.GroupBy(c => $"{c.Table}.{c.Column}", StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.Sum(c => c.Count), StringComparer.Ordinal);
    }
}
