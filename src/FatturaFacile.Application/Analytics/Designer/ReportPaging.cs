// <copyright file="ReportPaging.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Semantic;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>Cuts one page out of a report.</summary>
public static class ReportPaging
{
    /// <summary>The highest page number.</summary>
    public const int MaxPage = 100_000;

    /// <summary>Gets one page of the rows.</summary>
    /// <param name="table">The whole report.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The rows of a page.</param>
    /// <returns>The rows of that page and their description.</returns>
    public static ReportResultDto Cut(ReportTable table, int? page, int? perPage)
    {
        ArgumentNullException.ThrowIfNull(table);
        var number = page ?? 1;
        var size = perPage ?? ReportEngine.DefaultPerPage;
        var total = table.Rows.Count;
        var skip = (int)Math.Min((long)(number - 1) * size, total);
        return new ReportResultDto(
            table.Columns,
            [.. table.Rows.Skip(skip).Take(size)],
            new ReportMetaDto(
                table.Dataset,
                number,
                size,
                total,
                Math.Max(1, (total + size - 1) / size),
                table.Truncated,
                table.RowLimit,
                table.Period,
                table.ComparisonPeriod));
    }
}
