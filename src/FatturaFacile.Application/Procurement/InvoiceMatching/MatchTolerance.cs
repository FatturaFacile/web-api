// <copyright file="MatchTolerance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// The tolerance a matching run applies to a line (Laravel "MatchTolerance"): what an invoice may exceed the order by in price
/// and in quantity, as a percentage or as an absolute value, whichever is larger.
/// </summary>
/// <param name="PricePercent">The price tolerance in percent.</param>
/// <param name="PriceAmount">The price tolerance as an amount.</param>
/// <param name="QuantityPercent">The quantity tolerance in percent.</param>
/// <param name="QuantityAmount">The quantity tolerance as a quantity.</param>
/// <param name="RuleId">The rule the tolerance comes from, or <see langword="null"/> for the company settings.</param>
/// <param name="Source">The scope of the rule, or "settings".</param>
public sealed record MatchTolerance(decimal PricePercent, decimal PriceAmount, decimal QuantityPercent, decimal QuantityAmount, Guid? RuleId = null, string Source = MatchTolerance.SettingsSource)
{
    /// <summary>
    /// The source of the tolerance of the company settings.
    /// </summary>
    public const string SettingsSource = "settings";

    /// <summary>
    /// Gets the key that tells two tolerances apart in the snapshot of a run.
    /// </summary>
    public string Key => Source + ":" + (RuleId?.ToString() ?? SettingsSource);

    /// <summary>
    /// Computes the amount variance a line may have.
    /// </summary>
    /// <param name="orderedLineAmount">The ordered value of the line.</param>
    /// <returns>The larger of the percentage of the value and the absolute tolerance.</returns>
    public decimal AllowedAmount(decimal orderedLineAmount) =>
        Math.Max(MatchAmounts.Round(Math.Abs(orderedLineAmount) * Math.Round(PricePercent / 100m, 8, MidpointRounding.AwayFromZero), 2), MatchAmounts.Round(PriceAmount, 2));

    /// <summary>
    /// Computes the quantity variance a line may have.
    /// </summary>
    /// <param name="billableQuantity">The quantity that can still be billed.</param>
    /// <returns>The larger of the percentage of the quantity and the absolute tolerance.</returns>
    public decimal AllowedQuantity(decimal billableQuantity) =>
        Math.Max(MatchAmounts.Round(Math.Abs(billableQuantity) * Math.Round(QuantityPercent / 100m, 8, MidpointRounding.AwayFromZero), 4), MatchAmounts.Round(QuantityAmount, 4));

    /// <summary>
    /// Describes the tolerance for the snapshot stored with a run.
    /// </summary>
    /// <returns>The values with the keys of the Laravel snapshot.</returns>
    public IReadOnlyDictionary<string, object?> ToSnapshot() => new Dictionary<string, object?>(StringComparer.Ordinal)
    {
        ["source"] = Source,
        ["rule_id"] = RuleId,
        ["price_tolerance_percent"] = ProcurementDecimal.Text(PricePercent),
        ["price_tolerance_amount"] = ProcurementDecimal.Text(PriceAmount),
        ["quantity_tolerance_percent"] = ProcurementDecimal.Text(QuantityPercent),
        ["quantity_tolerance_amount"] = ProcurementDecimal.Text(QuantityAmount, 4),
    };
}
