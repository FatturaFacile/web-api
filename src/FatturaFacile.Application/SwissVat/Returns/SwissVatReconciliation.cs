// <copyright file="SwissVatReconciliation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Builds the two schedules of the reconciliation of a return: the source movements that fed it and its AFC boxes.
/// </summary>
public static class SwissVatReconciliation
{
    /// <summary>
    /// The prefix of the translation key of a box.
    /// </summary>
    public const string BoxLabelPrefix = "swiss_vat.boxes.";

    /// <summary>
    /// Builds the source lines stored with a calculation.
    /// </summary>
    /// <param name="result">The calculation result.</param>
    /// <param name="salesCount">The number of sales lines.</param>
    /// <param name="purchaseCount">The number of purchase lines.</param>
    /// <param name="bezugsteuerCount">The number of reverse-charge entries.</param>
    /// <param name="adjustmentCount">The number of input tax adjustments.</param>
    /// <returns>The sales, purchases, reverse-charge and adjustment lines.</returns>
    public static IReadOnlyList<SwissVatReconciliationLineDto> Build(
        SwissVatCalculationResult result,
        int salesCount,
        int purchaseCount,
        int bezugsteuerCount,
        int adjustmentCount)
    {
        ArgumentNullException.ThrowIfNull(result);
        return
        [
            new SwissVatReconciliationLineDto("sales", salesCount)
            {
                TotalTurnover = Two(result.Box200TotalTurnover),
                InvoicedVat = Two(result.InvoicedVatTotal),
            },
            new SwissVatReconciliationLineDto("purchases", purchaseCount)
            {
                DeductibleInputVat = Two(Amount(result, "400")),
            },
            new SwissVatReconciliationLineDto("bezugsteuer", bezugsteuerCount)
            {
                Base = Two(result.BezugsteuerBase),
                Tax = Two(result.BezugsteuerTax),
            },
            new SwissVatReconciliationLineDto("adjustments", adjustmentCount)
            {
                Box410 = Two(Amount(result, "410")),
                Box415 = Two(Amount(result, "415")),
                Box420 = Two(Amount(result, "420")),
            },
        ];
    }

    /// <summary>
    /// Builds the box schedule of a return, in the order of the form.
    /// </summary>
    /// <param name="boxes">The stored boxes.</param>
    /// <param name="labels">The localized labels by translation key; the key is used when one is missing.</param>
    /// <returns>The box lines.</returns>
    public static IReadOnlyList<SwissVatBoxLineDto> Schedule(IReadOnlyList<AfcBoxEntry> boxes, IReadOnlyDictionary<string, string> labels)
    {
        ArgumentNullException.ThrowIfNull(boxes);
        ArgumentNullException.ThrowIfNull(labels);
        return
        [
            .. boxes.Select(b => new SwissVatBoxLineDto(
                b.Code,
                b.Section,
                BoxLabelPrefix + b.Code,
                labels.GetValueOrDefault(BoxLabelPrefix + b.Code, BoxLabelPrefix + b.Code),
                Two(b.Amount),
                b.BaseAmount is { } baseAmount ? Two(baseAmount) : null,
                b.RatePercent is { } rate ? Two(rate) : null,
                b.TaxAmount is { } tax ? Two(tax) : null,
                SourceCount: 0,
                b.EpochBoxAlias)),
        ];
    }

    private static decimal Amount(SwissVatCalculationResult result, string code) =>
        result.Boxes.FirstOrDefault(b => string.Equals(b.Code, code, StringComparison.Ordinal))?.Amount ?? 0m;

    private static string Two(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);
}
