// <copyright file="StatementLines.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Writes the lines of a generated statement.</summary>
public static class StatementLines
{
    /// <summary>Builds the lines in the order of the catalogue.</summary>
    /// <param name="catalog">The catalogue.</param>
    /// <param name="totals">The rounded amounts.</param>
    /// <param name="exact">The exact amounts.</param>
    /// <param name="comparative">The comparative amounts.</param>
    /// <returns>The lines.</returns>
    public static IReadOnlyList<StatutoryLineDto> Build(
        LineCatalog catalog,
        IReadOnlyDictionary<string, decimal> totals,
        IReadOnlyDictionary<string, decimal> exact,
        IReadOnlyDictionary<string, decimal>? comparative)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        var levels = new Dictionary<string, int>(StringComparer.Ordinal);
        var lines = new List<StatutoryLineDto>();
        foreach (var line in catalog.Lines)
        {
            var level = line.ParentCode is not null && levels.TryGetValue(line.ParentCode, out var above) ? above + 1 : 0;
            levels[line.Code] = level;
            lines.Add(new StatutoryLineDto
            {
                Code = line.Code,
                ParentCode = line.ParentCode is not null && catalog.Has(line.ParentCode) ? line.ParentCode : null,
                Sign = line.Sign,
                Side = line.Side,
                SortOrder = line.SortOrder,
                Level = level,
                IsLeaf = catalog.IsLeaf(line.Code),
                IsTotal = !catalog.IsLeaf(line.Code),
                IsRounding = line.IsRounding,
                XbrlElement = line.XbrlElement,
                Amount = SfMoney.Text(totals.Of(line.Code)),
                ExactAmount = SfMoney.Text(exact.Of(line.Code)),
                ComparativeAmount = comparative is null ? null : SfMoney.Text(comparative.Of(line.Code)),
            });
        }

        return lines;
    }
}
