// <copyright file="AssetRegisterPdfWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.AssetManagement.Register;

/// <summary>Renders the register as a PDF with the translated column titles.</summary>
/// <param name="renderer">The tabular PDF renderer.</param>
/// <param name="translator">The translator.</param>
public sealed class AssetRegisterPdfWriter(ITabularPdfRenderer renderer, ITranslator translator)
{
    private static readonly (string Key, string English)[] Titles =
    [
        ("code", "Code"), ("asset_name", "Asset"), ("cost_start", "Cost at start"), ("additions", "Additions"),
        ("improvements", "Improvements"), ("disposals_cost", "Disposals"), ("cost_end", "Cost at end"),
        ("depreciation_year", "Depreciation"), ("accumulated_end", "Accumulated"), ("value_adjustments", "Adjustments"),
        ("net_book_value_end", "Net book value"),
    ];

    /// <summary>Renders the register.</summary>
    /// <param name="header">The heading.</param>
    /// <param name="rows">The rows.</param>
    /// <param name="totals">The grand totals.</param>
    /// <param name="locale">The language, or <see langword="null"/> for the language of the request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    public Task<LedgerExportFile> WriteAsync(
        AssetRegisterHeaderDto header,
        IReadOnlyList<AssetRegisterRowDto> rows,
        AssetRegisterTotalsDto totals,
        string? locale,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(header);
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(totals);
        return WriteCoreAsync(header, rows, totals, locale, cancellationToken);
    }

    private static string[] Money(string code, string name, AssetRegisterTotalsDto t) =>
    [
        code, name, t.CostStart, t.Additions, t.ImprovementsYear, t.DisposalsCost, t.CostEnd, t.DepreciationYear,
        t.AccumulatedEnd, t.ValueAdjustments, t.NetBookValueEnd,
    ];

    private async Task<LedgerExportFile> WriteCoreAsync(
        AssetRegisterHeaderDto header,
        IReadOnlyList<AssetRegisterRowDto> rows,
        AssetRegisterTotalsDto totals,
        string? locale,
        CancellationToken cancellationToken)
    {
        var language = LocaleCode.ResolveBestMatch(locale);
        var title = await LabelAsync("title", "Asset register", language, cancellationToken).ConfigureAwait(false);
        var columns = new List<string>(Titles.Length);
        foreach (var (key, english) in Titles)
        {
            columns.Add(await LabelAsync(key, english, language, cancellationToken).ConfigureAwait(false));
        }

        var year = header.Year.ToString(CultureInfo.InvariantCulture);
        var subtitle = string.Join(" - ", new[] { header.LegalName, header.TaxId, header.LegalReference, header.Currency, header.LedgerType }.Where(part => part.Length > 0));
        List<IReadOnlyList<string>> lines = [.. rows.Select(r => Money(r.AssetNumber, r.Name, r))];
        lines.Add(Money(string.Empty, await LabelAsync("total", "Total", language, cancellationToken).ConfigureAwait(false), totals));
        var document = new TabularPdfDocument(title + " " + year, subtitle, columns, lines, []);
        var bytes = await renderer.RenderAsync(document, 1, cancellationToken).ConfigureAwait(false);
        return new LedgerExportFile(bytes, "application/pdf", $"asset-register-{year}-{header.LedgerType}-{header.Jurisdiction}.pdf");
    }

    private async Task<string> LabelAsync(string key, string english, LocaleCode? locale, CancellationToken cancellationToken) =>
        await translator.TranslateAsync("assetApi.register." + key, locale, parameters: null, cancellationToken).ConfigureAwait(false) ?? english;
}
