// <copyright file="ExportCostingReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.AgentCommissions.Exports;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Reports;

/// <summary>Handles <see cref="ExportCostingReportQuery"/>.</summary>
/// <param name="builder">The reports.</param>
/// <param name="pdf">The PDF renderer.</param>
/// <param name="clock">The clock.</param>
public sealed class ExportCostingReportQueryHandler(CostingReportBuilder builder, ITabularPdfRenderer pdf, TimeProvider clock)
    : IRequestHandler<ExportCostingReportQuery, CostingReportFile>
{
    private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower, WriteIndented = true };

    /// <inheritdoc/>
    public Task<CostingReportFile> Handle(ExportCostingReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static object?[] Cells(VarianceOrderRow row) =>
    [
        row.OrderNumber, row.SettledOn.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), row.DepartmentCode, row.StandardCostForOutput, row.ActualCost,
        row.MaterialUsageVariance, row.MaterialPriceVariance, row.ScrapYieldVariance, row.LaborEfficiencyVariance, row.LaborRateVariance, row.MachineEfficiencyVariance, row.MachineRateVariance, row.SubcontractingVariance, row.OverheadAbsorptionVariance, row.TotalVariance,
    ];

    private static object?[] Cells(WipRow row) =>
    [
        row.OrderNumber, row.ItemCode, row.ItemName, row.DepartmentCode, row.Status, row.Amounts.DirectProductionCost, row.Amounts.AbsorbedIndustrialOverhead,
        row.Amounts.ExcludedNonProductionCost, row.Amounts.ProductionCost, row.Amounts.WriteDown, row.Amounts.Valuation, row.Amounts.WipBalance,
    ];

    private static string Text(object? cell) => Convert.ToString(cell, CultureInfo.InvariantCulture) ?? string.Empty;

    private async Task<CostingReportFile> HandleCoreAsync(ExportCostingReportQuery request, CancellationToken cancellationToken)
    {
        var wip = string.Equals(request.Dataset, "wip", StringComparison.Ordinal);
        var format = string.IsNullOrEmpty(request.Format) ? "csv" : request.Format;
        var report = await builder.BuildAsync(request.Filter, cancellationToken).ConfigureAwait(false);
        var name = string.Create(CultureInfo.InvariantCulture, $"manufacturing-costing-{(wip ? "wip" : "variance")}-{clock.GetUtcNow():yyyyMMdd}.{format}");
        if (string.Equals(format, "json", StringComparison.Ordinal))
        {
            return new(name, "application/json", JsonSerializer.SerializeToUtf8Bytes(report, Json));
        }

        var columns = wip ? CostingReportLabels.WipColumns : CostingReportLabels.VarianceColumns;
        var header = columns.Select(c => request.Labels.GetValueOrDefault(c, c)).ToList();
        List<object?[]> rows = wip ? [.. report.WipSchedule.Rows.Select(Cells)] : [.. report.Orders.Select(Cells)];
        var titleKey = wip ? "title_wip_" + report.WipSchedule.Standard : "title_variance";
        var title = request.Labels.GetValueOrDefault(titleKey, titleKey);
        if (string.Equals(format, "xlsx", StringComparison.Ordinal))
        {
            var workbook = new XlsxWorkbookWriter().AddSheet(wip ? "WIP" : "Variances", header, rows).ToArray();
            return new(name, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", workbook);
        }

        var texts = rows.ConvertAll(r => (IReadOnlyList<string>)[.. r.Select(Text)]);
        if (string.Equals(format, "pdf", StringComparison.Ordinal))
        {
            var document = await pdf.RenderAsync(new(title, string.Empty, header, texts, []), 1, cancellationToken).ConfigureAwait(false);
            return new(name, "application/pdf", document);
        }

        return new(name, "text/csv; charset=UTF-8", CsvDocument.ToBytes([header, .. texts]));
    }
}
