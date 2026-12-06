// <copyright file="CalculateFranchisingRoyaltyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.BoundedContext.FranchisingAffiliates;

/// <summary>
/// Validates <see cref="CalculateFranchisingRoyaltyCommand"/> with the rules of the Laravel form request.
/// </summary>
public sealed class CalculateFranchisingRoyaltyCommandValidator : AbstractValidator<CalculateFranchisingRoyaltyCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CalculateFranchisingRoyaltyCommandValidator"/> class.
    /// </summary>
    public CalculateFranchisingRoyaltyCommandValidator()
    {
        this.OptionalText(c => c.AffiliateCode.Value, "affiliate_code", 40);
        this.OptionalText(c => c.FranchisorBrand.Value, "franchisor_brand", 120);
        this.RequiredText(c => c.StoreName.Value, "store_name", 160);
        this.OptionalExactText(c => c.Country.Value, "country", 2);
        this.OptionalExactText(c => c.Currency.Value, "currency", 3);
        this.RequiredNumber(c => c.SellOutTurnover.Value, "sell_out_turnover", min: 0m, max: null);
        this.OptionalNumber(c => c.RoyaltyRatePct.Value, "royalty_rate_pct", min: 0m, max: 30m);
        this.OptionalNumber(c => c.MarketingFundRatePct.Value, "marketing_fund_rate_pct", min: 0m, max: 15m);
        this.OptionalText(c => c.PushedPriceListVersion.Value, "pushed_price_list_version", 40);
        this.OptionalNumber(c => c.NetworkAvgTurnover.Value, "network_avg_turnover", min: 1m, max: null);
    }
}
