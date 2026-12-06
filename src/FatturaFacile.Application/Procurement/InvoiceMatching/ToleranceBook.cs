// <copyright file="ToleranceBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// The tolerance rules of a tenant and the company defaults, ready to answer for the supplier of one order (Laravel
/// "InvoiceMatchToleranceResolver"). The narrowest scope wins, then the lowest priority, then the oldest rule.
/// </summary>
/// <param name="rules">The active rules.</param>
/// <param name="defaults">The tolerance of the company settings for the supplier.</param>
/// <param name="supplierId">The supplier of the order.</param>
public sealed class ToleranceBook(IReadOnlyList<InvoiceMatchToleranceRule> rules, MatchTolerance defaults, Guid? supplierId)
{
    /// <summary>
    /// Resolves the tolerance of a line.
    /// </summary>
    /// <param name="itemCategory">The item category of the order line.</param>
    /// <param name="matchType">The kind of matching (see <see cref="InvoiceMatchTypes"/>).</param>
    /// <param name="currency">The currency of the invoice.</param>
    /// <returns>The tolerance of the best rule, or the company defaults.</returns>
    public MatchTolerance Resolve(string? itemCategory, string matchType, string? currency)
    {
        var rule = rules
            .Where(r => Applies(r, itemCategory, matchType, currency))
            .OrderByDescending(r => ToleranceScopes.Specificity(r.Scope))
            .ThenBy(r => r.Priority)
            .ThenBy(r => r.CreatedAt)
            .FirstOrDefault();
        return rule is null
            ? defaults
            : new MatchTolerance(rule.PriceTolerancePercent, rule.PriceToleranceAmount, rule.QuantityTolerancePercent, rule.QuantityToleranceAmount, rule.Id, rule.Scope);
    }

    private bool Applies(InvoiceMatchToleranceRule rule, string? itemCategory, string matchType, string? currency)
    {
        if (rule.MatchType is not null && !string.Equals(rule.MatchType, matchType, StringComparison.Ordinal))
        {
            return false;
        }

        if (rule.Currency is not null && currency is not null && !string.Equals(rule.Currency, currency, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var supplierFits = rule.SupplierId is not null && rule.SupplierId == supplierId;
        var categoryFits = rule.ItemCategory is not null && itemCategory is not null && string.Equals(rule.ItemCategory, itemCategory, StringComparison.OrdinalIgnoreCase);
        return rule.Scope switch
        {
            ToleranceScopes.Tenant => true,
            ToleranceScopes.Supplier => supplierFits,
            ToleranceScopes.ItemCategory => categoryFits,
            ToleranceScopes.Rule => (rule.SupplierId is null || supplierFits) && (rule.ItemCategory is null || categoryFits),
            _ => false,
        };
    }
}
