// <copyright file="ToleranceRuleSettingsFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Turns the input of a tolerance rule into the values the rule stores: the defaults of the omitted fields and the scales of the
/// columns.
/// </summary>
public static class ToleranceRuleSettingsFactory
{
    /// <summary>
    /// Builds the values of a rule.
    /// </summary>
    /// <param name="input">The validated input.</param>
    /// <returns>The values.</returns>
    public static ToleranceRuleSettings Build(ToleranceRuleInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return new ToleranceRuleSettings(
            input.Name!.Trim(),
            input.Scope!.Trim(),
            input.SupplierId,
            string.IsNullOrWhiteSpace(input.ItemCategory) ? null : input.ItemCategory.Trim(),
            string.IsNullOrWhiteSpace(input.MatchType) ? null : input.MatchType.Trim(),
            input.Priority ?? InvoiceMatchToleranceRule.DefaultPriority,
            MatchAmounts.Round(input.PriceTolerancePercent ?? 0m, 2),
            MatchAmounts.Round(input.PriceToleranceAmount ?? 0m, 2),
            MatchAmounts.Round(input.QuantityTolerancePercent ?? 0m, 2),
            MatchAmounts.Round(input.QuantityToleranceAmount ?? 0m, 4),
            string.IsNullOrWhiteSpace(input.Currency) ? null : input.Currency.Trim(),
            input.IsActive ?? true,
            string.IsNullOrWhiteSpace(input.Notes) ? null : input.Notes.Trim());
    }
}
