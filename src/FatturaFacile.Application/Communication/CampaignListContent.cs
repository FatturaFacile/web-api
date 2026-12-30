// <copyright file="CampaignListContent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>A stored recipient list.</summary>
/// <param name="Columns">The merge fields.</param>
/// <param name="EmailColumn">The field of the address.</param>
/// <param name="Rows">The recipients, one value per field.</param>
public sealed record CampaignListContent(IReadOnlyList<CampaignListColumn> Columns, string EmailColumn, IReadOnlyList<IReadOnlyList<string>> Rows)
{
    /// <summary>Gets the values of a recipient by field name.</summary>
    /// <param name="row">The values of the recipient.</param>
    /// <returns>The values.</returns>
    public IReadOnlyDictionary<string, string> Fields(IReadOnlyList<string> row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return Columns.Select((column, i) => (column.Name, Value: i < row.Count ? row[i] : string.Empty))
            .ToDictionary(p => p.Name, p => p.Value, StringComparer.Ordinal);
    }

    /// <summary>Gets the address of a recipient.</summary>
    /// <param name="row">The values of the recipient.</param>
    /// <returns>The address.</returns>
    public string AddressOf(IReadOnlyList<string> row) => Fields(row).GetValueOrDefault(EmailColumn, string.Empty);
}
