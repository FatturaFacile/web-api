// <copyright file="WipValuationExporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Domain.IndustrialCosting;

namespace FatturaFacile.Application.IndustrialCosting.Wip;

/// <summary>Writes the valuation schedule as CSV, JSON, Excel or PDF with translated headings.</summary>
/// <param name="translator">The translator.</param>
/// <param name="pdf">The PDF renderer.</param>
public sealed class WipValuationExporter(ITranslator translator, ITabularPdfRenderer pdf)
{
    private static readonly (string Key, string Fallback, Func<WipInventoryValuation, object> Value)[] Columns =
    [
        ("product_label", "Item", r => r.ProductLabel ?? string.Empty),
        ("item_type", "Type", r => r.ItemType),
        ("quantity", "Quantity", r => r.Quantity),
        ("completion_percentage", "Completion %", r => r.CompletionPercentage),
        ("direct_cost_component", "Direct component", r => r.DirectCostComponent),
        ("indirect_industrial_overhead_component", "Capitalized industrial overhead", r => r.IndirectIndustrialOverheadComponent),
        ("excluded_sub_activity_cost", "Sub-activity cost (excluded)", r => r.ExcludedSubActivityCost),
        ("excluded_admin_commercial_cost", "Administrative and commercial cost (excluded)", r => r.ExcludedAdminCommercialCost),
        ("unit_valuation", "Unit value", r => r.UnitValuation),
        ("total_valuation", "Total value", r => r.TotalValuation),
    ];

    private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower, WriteIndented = true };

    /// <summary>Gets the supported formats.</summary>
    public static IReadOnlyList<string> Formats { get; } = ["csv", "json", "xlsx", "pdf"];

    /// <summary>Writes the file.</summary>
    /// <param name="rows">The lines of one period and standard.</param>
    /// <param name="command">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    public Task<WipExportFile> ExportAsync(IReadOnlyList<WipInventoryValuation> rows, ExportWipValuationCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(command);
        return WriteAsync(rows, command, cancellationToken);
    }

    private static string Name(ExportWipValuationCommand command, string extension) => string.Create(
        CultureInfo.InvariantCulture,
        $"wip-valuation-{(string.Equals(command.Standard, AccountingStandards.ItalianOic13, StringComparison.Ordinal) ? "it_oic13" : "ch_bab_fer")}-{command.FiscalYear:0000}-{command.Month:00}.{extension}");

    private static byte[] WriteJson(IReadOnlyList<WipInventoryValuation> rows, ExportWipValuationCommand command) => JsonSerializer.SerializeToUtf8Bytes(
        new
        {
            command.Standard,
            Year = command.FiscalYear,
            command.Month,
            Lines = rows.Select(r => Columns.ToDictionary(c => c.Key, c => c.Value(r), StringComparer.Ordinal)),
            Total = rows.Sum(r => r.TotalValuation),
        },
        Json);

    private static byte[] WriteCsv(IReadOnlyList<string> headers, IReadOnlyList<WipInventoryValuation> rows)
    {
        var text = new StringBuilder();
        _ = text.Append(CsvLine(headers)).Append("\r\n");
        foreach (var row in rows)
        {
            _ = text.Append(CsvLine(Columns.Select(c => Convert.ToString(c.Value(row), CultureInfo.InvariantCulture)!))).Append("\r\n");
        }

        return [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(text.ToString())];
    }

    private static string CsvLine(IEnumerable<string> cells) => string.Join(
        ';', cells.Select(cell => "\"" + LedgerAccountsExporter.Neutralize(cell).Replace("\"", "\"\"", StringComparison.Ordinal) + "\""));

    private async Task<WipExportFile> WriteAsync(IReadOnlyList<WipInventoryValuation> rows, ExportWipValuationCommand command, CancellationToken cancellationToken)
    {
        if (string.Equals(command.Format, "json", StringComparison.Ordinal))
        {
            return new WipExportFile(WriteJson(rows, command), "application/json", Name(command, "json"));
        }

        var headers = new List<string>(Columns.Length);
        foreach (var (key, fallback, _) in Columns)
        {
            headers.Add(await TextAsync("export." + key, fallback, parameters: null, cancellationToken).ConfigureAwait(false));
        }

        if (string.Equals(command.Format, "csv", StringComparison.Ordinal))
        {
            return new WipExportFile(WriteCsv(headers, rows), "text/csv", Name(command, "csv"));
        }

        var types = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var type in WipItemTypes.All)
        {
            types[type] = await TextAsync("itemType." + type, type, parameters: null, cancellationToken).ConfigureAwait(false);
        }

        var cells = rows
            .Select(r => Columns.Select(c => c.Value(r) switch
            {
                decimal amount => (object)amount,
                var text => LedgerAccountsExporter.Neutralize(types.GetValueOrDefault((string)text, (string)text)),
            }).ToList())
            .ToList();
        if (string.Equals(command.Format, "xlsx", StringComparison.Ordinal))
        {
            var workbook = new XlsxWorkbookWriter().AddSheet("WIP", headers, cells).ToArray();
            return new WipExportFile(workbook, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", Name(command, "xlsx"));
        }

        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["month"] = command.Month, ["year"] = command.FiscalYear };
        var title = await TextAsync("export.title_" + command.Standard, "Inventory valuation " + command.Standard, parameters, cancellationToken).ConfigureAwait(false);
        var table = cells.ConvertAll(row => (IReadOnlyList<string>)[.. row.Select(cell => cell is decimal amount ? amount.ToString("N2", CultureInfo.InvariantCulture) : (string)cell)]);
        var total = rows.Sum(r => r.TotalValuation).ToString("N2", CultureInfo.InvariantCulture);
        var document = new TabularPdfDocument(title, string.Empty, headers, table, [headers[^1] + ": " + total]);
        return new WipExportFile(await pdf.RenderAsync(document, 1, cancellationToken).ConfigureAwait(false), "application/pdf", Name(command, "pdf"));
    }

    private async Task<string> TextAsync(string key, string fallback, IReadOnlyDictionary<string, object?>? parameters, CancellationToken cancellationToken) =>
        await translator.TranslateAsync("industrialCostingApi." + key, parameters: parameters, cancellationToken: cancellationToken).ConfigureAwait(false) ?? fallback;
}
