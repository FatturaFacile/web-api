// <copyright file="CrossBorderReadinessRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.CrossBorder;

/// <summary>
/// The checks of a cross-border sales document (Laravel "CrossBorderReadinessValidator"). The product master is not
/// migrated: a line is a goods line when it names a product or a tariff code, and its net weight cannot be verified.
/// </summary>
public static class CrossBorderReadinessRules
{
    /// <summary>
    /// Checks a document.
    /// </summary>
    /// <param name="tenantCountry">The country of the company.</param>
    /// <param name="customerCountry">The country of the customer.</param>
    /// <param name="incoterm">The Incoterm of the document.</param>
    /// <param name="items">The lines in document order.</param>
    /// <returns>The outcome.</returns>
    public static CrossBorderReadinessDto Check(string? tenantCountry, string? customerCountry, string? incoterm, IReadOnlyList<InvoiceItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        var regime = CrossBorderVatRegimeResolver.Resolve(tenantCountry, customerCountry);
        if (string.Equals(regime.Regime, CrossBorderVatRegimeResolver.Domestic, StringComparison.Ordinal))
        {
            return new CrossBorderReadinessDto(CrossBorder: false, Regime: null, Ready: true, []);
        }

        var issues = new List<CrossBorderIssueDto>();
        if (string.IsNullOrEmpty(incoterm))
        {
            issues.Add(new CrossBorderIssueDto("incoterm_missing", Line: null));
        }
        else if (!Incoterms.IsValid(incoterm))
        {
            issues.Add(new CrossBorderIssueDto("incoterm_invalid", Line: null));
        }

        for (var index = 0; index < items.Count; index++)
        {
            AddLineIssues(items[index], index, issues);
        }

        return new CrossBorderReadinessDto(CrossBorder: true, regime, issues.Count == 0, issues);
    }

    private static void AddLineIssues(InvoiceItem item, int index, List<CrossBorderIssueDto> issues)
    {
        // A service or free-text line carries no goods data.
        if (item.ProductId is null && string.IsNullOrEmpty(item.TaricCode))
        {
            return;
        }

        if (string.IsNullOrEmpty(item.TaricCode))
        {
            issues.Add(new CrossBorderIssueDto("hs_code_missing", index));
        }

        if (string.IsNullOrEmpty(item.CountryOfOrigin))
        {
            issues.Add(new CrossBorderIssueDto("origin_country_missing", index));
        }

        issues.Add(new CrossBorderIssueDto("net_weight_missing", index));
    }
}
