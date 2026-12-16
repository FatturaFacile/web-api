// <copyright file="ExportMarginsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AgentCommissions.Exports;
using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>Handles <see cref="ExportMarginsQuery"/>: at most 500 rows of the explorer page asked.</summary>
/// <param name="explorer">The explorer.</param>
/// <param name="clock">The clock.</param>
public sealed class ExportMarginsQueryHandler(MarginExplorer explorer, TimeProvider clock) : IRequestHandler<ExportMarginsQuery, MarginFileDto>
{
    private const int MaxRows = 500;

    private const string XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    private static readonly string[] Header =
    [
        "Entity", "Quantity", "Gross revenue", "Discounts", "Credit notes", "Net revenue", "Direct COGS", "Allocated overheads", "Gross margin",
        "Gross margin %", "Net commercial margin", "Full industrial margin", "Margin % (selected tier)", "ABC class",
    ];

    /// <inheritdoc/>
    public Task<MarginFileDto> Handle(ExportMarginsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Filter, cancellationToken);
    }

    private static object?[] Cells(MarginRowDto row)
    {
        var m = row.Metrics;
        return
        [
            row.Label, m.Quantity, m.GrossRevenue, m.Discounts, m.CreditNotes, m.NetRevenue, m.DirectCogs, m.AllocatedOverheads, m.GrossMargin,
            m.GrossMarginPercent, m.CommercialMargin, m.FullIndustrialMargin, m.MarginPercent, row.AbcClass,
        ];
    }

    private async Task<MarginFileDto> HandleCoreAsync(MarginFilter filter, CancellationToken cancellationToken)
    {
        var page = await explorer.ExploreAsync(filter, MaxRows, cancellationToken).ConfigureAwait(false);
        var rows = page.Data.Select(Cells).ToList();
        var name = string.Create(CultureInfo.InvariantCulture, $"margins-{page.GroupBy}-{clock.GetUtcNow():yyyyMMdd}");
        if (string.Equals(filter.Format, "xlsx", StringComparison.Ordinal))
        {
            var workbook = new XlsxWorkbookWriter().AddSheet("Margins", Header, rows).ToArray();
            return new MarginFileDto(name + ".xlsx", XlsxContentType, workbook);
        }

        var lines = rows.ConvertAll(r => (IReadOnlyList<string>)[.. r.Select(c => Convert.ToString(c, CultureInfo.InvariantCulture) ?? string.Empty)]);
        return new MarginFileDto(name + ".csv", "text/csv; charset=UTF-8", CsvDocument.ToBytes([Header, .. lines]));
    }
}
