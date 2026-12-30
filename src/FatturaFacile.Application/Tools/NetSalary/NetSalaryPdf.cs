// <copyright file="NetSalaryPdf.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Tools.Payroll;

namespace FatturaFacile.Application.Tools.NetSalary;

/// <summary>The printed net salary estimate.</summary>
internal static class NetSalaryPdf
{
    private const string Prefix = "TOOLS.NET_SALARY.";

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
        NetSalaryInput input,
        NetSalaryDto result,
        CancellationToken cancellationToken)
    {
        Task<string> Label(string key) => texts.GetAsync(Prefix + key, cancellationToken);

        List<ToolPayrollPrintRow> rows = [new(ToolPayrollPdf.Prefix + "GROSS", RatePercent: null, result.Gross.Month, result.Gross.Year)];
        rows.AddRange(result.Lines.Select(line => new ToolPayrollPrintRow(
            ToolPayrollPdf.Prefix + "LINE_" + line.Code.ToUpperInvariant(),
            line.RatePercent,
            -line.Month,
            -line.Year)));
        rows.Add(new(Prefix + "NET", RatePercent: null, result.Net.Month, result.Net.Year));
        if (result.NetEur is { } eur)
        {
            rows.Add(new(Prefix + "NET_EUR", RatePercent: null, eur.Month, eur.Year));
        }

        List<string> notes = [];
        if (result.Source is { TariffCode.Length: > 0 } source)
        {
            notes.Add(await Label("TARIFF_CODE").ConfigureAwait(false) + ": " + input.Canton + " " + source.TariffCode);
        }

        if (result.Italy is { } italy)
        {
            (string Key, decimal Amount)[] figures =
            [
                ("IT_TAXABLE", italy.TaxableIncome),
                ("IT_GROSS_IRPEF", italy.GrossIrpef),
                ("IT_DEDUCTIONS", italy.Deductions),
                ("IT_SWISS_CREDIT", italy.SwissTaxCredit),
                ("IT_RESIDUAL", italy.ResidualIrpef),
                ("IT_SURCHARGES", italy.Surcharges),
                ("IT_DUE", italy.Due),
                ("IT_NET_YEAR", italy.NetYear),
            ];
            notes.Add(string.Empty);
            notes.Add(await Label("IT_TITLE").ConfigureAwait(false));
            foreach (var (key, amount) in figures)
            {
                notes.Add(await Label(key).ConfigureAwait(false) + ": EUR " + ToolPdfText.Money(amount));
            }
        }

        var situation = await Label("SITUATION_" + input.Situation!.ToUpperInvariant()).ConfigureAwait(false);
        var subtitle = string.Join(
            "   ",
            situation,
            input.Canton,
            result.SalariesPerYear.ToString(CultureInfo.InvariantCulture) + " x");
        return await ToolPayrollPdf.RenderAsync(
            renderer,
            texts,
            new ToolPayrollPrint(Prefix + "PDF_TITLE", "net-salary", result.Year, subtitle, rows, notes, result.Warnings),
            cancellationToken).ConfigureAwait(false);
    }
}
