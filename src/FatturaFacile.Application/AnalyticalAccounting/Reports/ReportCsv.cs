// <copyright file="ReportCsv.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.AnalyticalAccounting.Reports;

/// <summary>Writes the two reports as CSV, the way the Laravel module does with "fputcsv".</summary>
public static class ReportCsv
{
    /// <summary>The name of the contribution margin file.</summary>
    public const string MarginFileName = "contribution-margin.csv";

    /// <summary>The name of the comparison file.</summary>
    public const string ComparisonFileName = "direct-vs-apportioned.csv";

    private static readonly char[] SpecialCharacters = [',', '"', '\\', '\n', '\r', '\t', ' '];

    /// <summary>Writes the income statement: one line per level with its amount and, for the margins and the result, the percentage.</summary>
    /// <param name="report">The report.</param>
    /// <returns>The CSV text.</returns>
    public static string ContributionMargin(ContributionMarginReportDto report)
    {
        ArgumentNullException.ThrowIfNull(report);
        var s = report.Statement;
        var builder = new StringBuilder();
        Row(builder, "line", "amount", "margin_pct");
        Row(builder, "operating_revenues", Number(s.OperatingRevenues), "100.00");
        Row(builder, "direct_variable_costs", Number(s.DirectVariableCosts), string.Empty);
        Row(builder, "contribution_margin_1", Number(s.ContributionMargin1), Number(s.ContributionMargin1Pct));
        Row(builder, "direct_fixed_costs", Number(s.DirectFixedCosts), string.Empty);
        Row(builder, "contribution_margin_2", Number(s.ContributionMargin2), Number(s.ContributionMargin2Pct));
        Row(builder, "indirect_costs", Number(s.IndirectCosts), string.Empty);
        Row(builder, "apportioned_costs", Number(s.ApportionedCosts), string.Empty);
        Row(builder, "operating_result", Number(s.OperatingResult), Number(s.OperatingResultPct));
        return builder.ToString();
    }

    /// <summary>Writes the comparison: one line per center.</summary>
    /// <param name="report">The report.</param>
    /// <returns>The CSV text.</returns>
    public static string DirectVsApportioned(DirectVsApportionedReportDto report)
    {
        ArgumentNullException.ThrowIfNull(report);
        var builder = new StringBuilder();
        Row(builder, "code", "name", "direct_cost", "apportioned_in", "apportioned_out", "net_cost", "variance", "share_pct");
        foreach (var row in report.Rows)
        {
            Row(builder, row.Code, row.Name, Number(row.DirectCost), Number(row.ApportionedIn), Number(row.ApportionedOut), Number(row.NetCost), Number(row.Variance), Number(row.SharePct));
        }

        return builder.ToString();
    }

    private static string Number(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static void Row(StringBuilder builder, params string[] fields) =>
        _ = builder.AppendJoin(',', fields.Select(Quote)).Append('\n');

    private static string Quote(string field) =>
        field.IndexOfAny(SpecialCharacters) < 0 ? field : "\"" + field.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
}
