// <copyright file="EmployerCostPdf.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Tools.Payroll;

namespace FatturaFacile.Application.Tools.EmployerCost;

/// <summary>The printed employer cost estimate.</summary>
internal static class EmployerCostPdf
{
    private const string Prefix = "TOOLS.EMPLOYER_COST.";

    /// <summary>Renders the estimate.</summary>
    /// <param name="renderer">The tabular PDF renderer.</param>
    /// <param name="texts">The translated labels.</param>
    /// <param name="input">What was entered.</param>
    /// <param name="result">The estimate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    public static async Task<LedgerExportFile> RenderAsync(
        ITabularPdfRenderer renderer,
        ToolTexts texts,
        EmployerCostInput input,
        EmployerCostDto result,
        CancellationToken cancellationToken)
    {
        Task<string> Label(string key) => texts.GetAsync(Prefix + key, cancellationToken);

        List<ToolPayrollPrintRow> rows = [new(ToolPayrollPdf.Prefix + "GROSS", RatePercent: null, result.Gross.Month, result.Gross.Year)];
        rows.AddRange(result.Lines.Select(line => new ToolPayrollPrintRow(
            ToolPayrollPdf.Prefix + "LINE_" + line.Code.ToUpperInvariant(),
            line.RatePercent,
            line.Month,
            line.Year)));
        rows.Add(new(Prefix + "CONTRIBUTIONS", result.SurchargePercent, result.Contributions.Month, result.Contributions.Year));
        rows.Add(new(Prefix + "TOTAL", RatePercent: null, result.Total.Month, result.Total.Year));

        List<string> notes =
        [
            await Label("AVERAGE_MONTH").ConfigureAwait(false) + ": CHF " + ToolPdfText.Money(result.AverageMonth),
            await Label("EMPLOYEE_NET").ConfigureAwait(false) + ": CHF " + ToolPdfText.Money(result.EmployeeNet.Month)
                + " / " + ToolPdfText.Money(result.EmployeeNet.Year),
        ];
        var subtitle = string.Join("   ", input.Canton, result.SalariesPerYear.ToString(CultureInfo.InvariantCulture) + " x");
        return await ToolPayrollPdf.RenderAsync(
            renderer,
            texts,
            new ToolPayrollPrint(Prefix + "PDF_TITLE", "employer-cost", result.Year, subtitle, rows, notes, result.Warnings),
            cancellationToken).ConfigureAwait(false);
    }
}
