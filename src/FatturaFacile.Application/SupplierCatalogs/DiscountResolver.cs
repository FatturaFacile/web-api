// <copyright file="DiscountResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SupplierCatalogs;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Picks the discount rule of an article: family, then manufacturer, then merchandise group.</summary>
/// <param name="rules">The rules of one supplier.</param>
public sealed class DiscountResolver(IEnumerable<SupplierDiscountMatrix> rules)
{
    private readonly ILookup<string, SupplierDiscountMatrix> _rules = rules.Where(r => r.IsActive).ToLookup(r => Key(r.RuleType, r.Code), StringComparer.Ordinal);

    /// <summary>Runs the resolve operation.</summary>
    /// <param name="family">The family.</param>
    /// <param name="manufacturer">The manufacturer.</param>
    /// <param name="group">The group.</param>
    /// <param name="on">The on.</param>
    /// <returns>The result of the resolve operation.</returns>
    public DiscountTerms? Resolve(string? family, string? manufacturer, string? group, DateOnly on)
    {
        var candidates = new List<string>();
        if (!string.IsNullOrEmpty(family))
        {
            if (!string.IsNullOrEmpty(manufacturer))
            {
                candidates.Add(Key(CatalogVocabulary.RuleFamily, manufacturer + ":" + family));
            }

            candidates.Add(Key(CatalogVocabulary.RuleFamily, family));
        }

        if (!string.IsNullOrEmpty(manufacturer))
        {
            candidates.Add(Key(CatalogVocabulary.RuleManufacturer, manufacturer));
        }

        if (!string.IsNullOrEmpty(group))
        {
            candidates.Add(Key(CatalogVocabulary.RuleMerchandiseGroup, group));
        }

        foreach (var candidate in candidates)
        {
            var best = _rules[candidate]
                .Where(r => (r.ValidFrom ?? DateOnly.MinValue) <= on && on <= (r.ValidUntil ?? DateOnly.MaxValue))
                .OrderByDescending(r => r.ValidFrom ?? DateOnly.MinValue)
                .FirstOrDefault();
            if (best is not null)
            {
                return new DiscountTerms(best.Discount1, best.Discount2, best.Discount3, best.NetOverridePrice, best.MultiplierOverride);
            }
        }

        return null;
    }

    private static string Key(string type, string code) => type + "|" + code.Trim().ToUpperInvariant();
}
