// <copyright file="AssetRegisterCsvWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Ledger.Export;

namespace FatturaFacile.Application.AssetManagement.Register;

/// <summary>Writes the register as a semicolon separated file.</summary>
public static class AssetRegisterCsvWriter
{
    /// <summary>The content type.</summary>
    public const string ContentType = "text/csv; charset=UTF-8";

    private static readonly string[] Columns =
    [
        "asset_number", "name", "category_code", "acquisition_date", "capitalization_date", "disposal_date", "depreciation_method",
        "rate_percent", "cost_start", "additions", "improvements_year", "disposals_cost", "cost_end", "accumulated_start",
        "depreciation_year", "disposals_accumulated", "accumulated_end", "value_adjustments", "net_book_value_end",
    ];

    /// <summary>Writes the rows.</summary>
    /// <param name="rows">The rows.</param>
    /// <param name="year">The year.</param>
    /// <param name="ledgerType">The ledger.</param>
    /// <returns>The file.</returns>
    public static LedgerExportFile Write(IReadOnlyList<AssetRegisterRowDto> rows, int year, string ledgerType)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var text = new StringBuilder();
        _ = text.Append(Line(Columns)).Append("\r\n");
        foreach (var row in rows)
        {
            _ = text.Append(Line(Cells(row))).Append("\r\n");
        }

        var name = "asset-register-" + year.ToString(CultureInfo.InvariantCulture) + "-" + ledgerType + ".csv";
        return new LedgerExportFile(Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(text.ToString())).ToArray(), ContentType, name);
    }

    private static string Line(IEnumerable<string> cells) =>
        string.Join(';', cells.Select(cell => "\"" + LedgerAccountsExporter.Neutralize(cell).Replace("\"", "\"\"", StringComparison.Ordinal) + "\""));

    private static string Day(DateOnly? date) => date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty;

    private static string[] Cells(AssetRegisterRowDto row) =>
    [
        row.AssetNumber, row.Name, row.CategoryCode, Day(row.AcquisitionDate), Day(row.CapitalizationDate), Day(row.DisposalDate), row.DepreciationMethod,
        row.RatePercent, row.CostStart, row.Additions, row.ImprovementsYear, row.DisposalsCost, row.CostEnd, row.AccumulatedStart,
        row.DepreciationYear, row.DisposalsAccumulated, row.AccumulatedEnd, row.ValueAdjustments, row.NetBookValueEnd,
    ];
}
