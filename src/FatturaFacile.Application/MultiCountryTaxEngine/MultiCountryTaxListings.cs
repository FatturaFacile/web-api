// <copyright file="MultiCountryTaxListings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.MultiCountryTaxEngine;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>The grid columns of the jurisdictions and the rule matrix.</summary>
public static class MultiCountryTaxListings
{
    /// <summary>Gets the columns of the jurisdictions.</summary>
    public static GridColumnMap<TaxJurisdiction> Jurisdictions { get; } = new GridColumnMap<TaxJurisdiction>()
        .Add("id", x => x.Id)
        .Add("country_code", x => x.CountryCode)
        .Add("currency_code", x => x.CurrencyCode)
        .Add("is_eu_member", x => x.IsEuMember)
        .Add("oss_supported", x => x.OssSupported);

    /// <summary>Gets the columns of the rule matrix.</summary>
    public static GridColumnMap<TaxMatrixRule> Rules { get; } = new GridColumnMap<TaxMatrixRule>()
        .Add("id", x => x.Id)
        .Add("rule_code", x => x.RuleCode)
        .Add("seller_country", x => x.SellerCountry)
        .Add("buyer_country", x => x.BuyerCountry)
        .Add("buyer_type", x => x.BuyerType)
        .Add("product_category", x => x.ProductCategory)
        .Add("regime", x => x.Regime)
        .Add("priority", x => x.Priority)
        .Add("valid_from", x => x.ValidFrom);
}
