// <copyright file="CalculateFranchisingRoyaltyBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.FranchisingAffiliates;

/// <summary>
/// Builds the royalty calculation of a franchising affiliate (Laravel "CalculateFranchisingRoyaltyHandler"): the royalty and the
/// marketing fund are percentages of the sell-out turnover, and the benchmark compares the turnover with the network average.
/// </summary>
public sealed class CalculateFranchisingRoyaltyBuilder : ISbcRecordBuilder<CalculateFranchisingRoyaltyCommand, SbcFranchisingAffiliate>
{
    private const decimal DefaultTurnover = 125_000m;
    private const decimal DefaultNetworkAverage = 100_000m;
    private const decimal MaxRoyalty = 30m;
    private const decimal MaxMarketingFund = 15m;

    /// <inheritdoc/>
    public Task<SbcFranchisingAffiliate> BuildAsync(CalculateFranchisingRoyaltyCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        var turnover = SbcMoney.ToCents(SbcMoney.Normalize(command.SellOutTurnover.Value ?? DefaultTurnover));
        var royaltyRate = Math.Clamp(command.RoyaltyRatePct.Value ?? 5m, 0m, MaxRoyalty);
        var fundRate = Math.Clamp(command.MarketingFundRatePct.Value ?? 2m, 0m, MaxMarketingFund);
        var royalty = SbcMoney.ToCents(SbcMoney.Percentage(turnover, royaltyRate));
        var fund = SbcMoney.ToCents(SbcMoney.Percentage(turnover, fundRate));
        var average = SbcMoney.ToCents(SbcMoney.Normalize(command.NetworkAvgTurnover.Value ?? DefaultNetworkAverage));
        var affiliate = new SbcFranchisingAffiliate
        {
            DossierId = command.DossierId.Value,
            AffiliateCode = command.AffiliateCode.Value ?? SbcCodes.Next("FRN-", 5),
            FranchisorBrand = command.FranchisorBrand.Value ?? "Alpine Retail Group",
            StoreName = command.StoreName.Value!,
            Country = command.Country.Value?.ToUpperInvariant() ?? "CH",
            Currency = (command.Currency.Value ?? "CHF").ToUpperInvariant(),
            SellOutTurnover = turnover,
            RoyaltyRatePct = SbcMoney.Round(royaltyRate, 2),
            MarketingFundRatePct = SbcMoney.Round(fundRate, 2),
            CalculatedRoyaltyAmount = royalty,
            CalculatedMarketingFundAmount = fund,
            TotalFeeInvoiceable = SbcMoney.ToCents(royalty + fund),
            PushedPriceListVersion = command.PushedPriceListVersion.Value ?? "PL-FRANCHISE-2026-V2",
            NetworkAvgTurnover = average,
            BenchmarkIndexPct = average > 0m ? SbcMoney.Round(turnover / average * 100m, 2) : 100m,
            Status = "royalties_invoiced",
        };
        return Task.FromResult(affiliate);
    }
}
