// <copyright file="ToolPayrollPdf.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.VatCompliance;

namespace FatturaFacile.Application.Tools.Payroll;

/// <summary>The shared layout of the printed payroll estimates: a table of item, rate, instalment and year, notes and the notice.</summary>
internal static class ToolPayrollPdf
{
    /// <summary>The prefix of the labels both tools share.</summary>
    public const string Prefix = "TOOLS.PAYROLL.";

    /// <summary>Renders the estimate.</summary>
    /// <param name="renderer">The tabular PDF renderer.</param>
    /// <param name="texts">The translated labels.</param>
    /// <param name="document">What to print.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    public static async Task<LedgerExportFile> RenderAsync(
        ITabularPdfRenderer renderer,
        ToolTexts texts,
        ToolPayrollPrint document,
        CancellationToken cancellationToken)
    {
        Task<string> Label(string key) => texts.GetAsync(Prefix + key, cancellationToken);

        var year = document.Year.ToString(CultureInfo.InvariantCulture);
        var title = await texts.GetAsync(document.TitleKey, cancellationToken).ConfigureAwait(false) + " " + year;
        string[] headers =
        [
            await Label("ITEM").ConfigureAwait(false),
            await Label("RATE").ConfigureAwait(false),
            await Label("PER_INSTALMENT").ConfigureAwait(false),
            await Label("PER_YEAR").ConfigureAwait(false),
        ];

        List<IReadOnlyList<string>> rows = [];
        foreach (var row in document.Rows)
        {
            rows.Add(
            [
                await texts.GetAsync(row.LabelKey, cancellationToken).ConfigureAwait(false),
                row.RatePercent is { } rate ? ToolPdfText.Number(rate) + " %" : string.Empty,
                ToolPdfText.Money(row.Month),
                ToolPdfText.Money(row.Year),
            ]);
        }

        List<string> footer = [.. document.Notes];
        foreach (var warning in document.Warnings)
        {
            footer.AddRange(ToolPdfText.Wrap(await Label("WARN_" + warning.ToUpperInvariant()).ConfigureAwait(false)));
        }

        footer.Add(string.Empty);
        footer.AddRange(ToolPdfText.Wrap(await Label("NOTICE").ConfigureAwait(false)));

        var pdf = new TabularPdfDocument(title, document.Subtitle, headers, rows, footer);
        var bytes = await renderer.RenderAsync(pdf, 1, cancellationToken).ConfigureAwait(false);
        return new LedgerExportFile(bytes, "application/pdf", document.FileName + "-" + year + ".pdf");
    }
}
