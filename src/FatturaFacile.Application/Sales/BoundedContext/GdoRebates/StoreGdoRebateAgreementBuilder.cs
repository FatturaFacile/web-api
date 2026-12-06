// <copyright file="StoreGdoRebateAgreementBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.GdoRebates;

/// <summary>
/// Builds a GDO rebate agreement (Laravel "CalculateGdoRebateAndAccrualHandler"): resolves the highest rate whose volume threshold
/// the sell-in volume reaches, computes the annual PFA rebate with the promotional contribution and provisions it month by month.
/// </summary>
public sealed class StoreGdoRebateAgreementBuilder : ISbcRecordBuilder<StoreGdoRebateAgreementCommand, SbcGdoRebateAgreement>
{
    private const decimal DefaultSellIn = 320_000m;
    private const decimal DefaultPromo = 4_500m;
    private const int DefaultMonths = 11;
    private const int Year = 12;
    private const int DefaultContractYear = 2026;

    /// <summary>
    /// Resolves the rebate rate of a sell-in volume: the highest rate among the tiers whose "min_volume" the volume reaches.
    /// </summary>
    /// <param name="volume">The sell-in volume.</param>
    /// <param name="tiers">The tiers ("min_volume" and "rate_pct").</param>
    /// <returns>The rate in percent, zero when no tier is reached.</returns>
    public static decimal ResolveRate(decimal volume, IEnumerable<JsonElement> tiers)
    {
        ArgumentNullException.ThrowIfNull(tiers);
        var rate = 0m;
        foreach (var tier in tiers)
        {
            if (volume >= SbcJson.Number(tier, "min_volume", 0m))
            {
                rate = Math.Max(rate, SbcJson.Number(tier, "rate_pct", 0m));
            }
        }

        return rate;
    }

    /// <inheritdoc/>
    public Task<SbcGdoRebateAgreement> BuildAsync(StoreGdoRebateAgreementCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        var tiers = command.TierBrackets.Value is { ValueKind: JsonValueKind.Array or JsonValueKind.Object } sent ? sent : DefaultTiers();
        var sellIn = SbcMoney.ToCents(SbcMoney.Normalize(command.SellInVolumeAmount.Value ?? DefaultSellIn));
        var promo = SbcMoney.ToCents(SbcMoney.Normalize(command.SellOutPromoContribution.Value ?? DefaultPromo));
        var rate = ResolveRate(sellIn, SbcJson.Items(tiers));
        var annual = SbcMoney.Normalize(SbcMoney.Percentage(sellIn, rate) + promo);
        var months = Math.Clamp(command.AccruedMonthsCount.Value ?? DefaultMonths, 1, Year);
        var monthly = SbcMoney.Normalize(SbcMoney.ToCents(annual) / Year);
        var agreement = new SbcGdoRebateAgreement
        {
            DossierId = command.DossierId.Value,
            AgreementCode = command.AgreementCode.Value ?? SbcCodes.Next("GDO-PFA-", 5),
            GdoChainName = command.GdoChainName.Value!,
            ContractYear = command.ContractYear.Value ?? DefaultContractYear,
            Currency = (command.Currency.Value ?? "EUR").ToUpperInvariant(),
            TierBrackets = tiers.GetRawText(),
            SellInVolumeAmount = sellIn,
            SellOutPromoContribution = promo,
            ResolvedTierRatePct = SbcMoney.Round(rate, 2),
            AnnualPfaRebateAmount = SbcMoney.ToCents(annual),
            MonthlyAccrualRateo = SbcMoney.ToCents(monthly),
            AccruedMonthsCount = months,
            TotalProvisionedAccrual = SbcMoney.ToCents(SbcMoney.Normalize(SbcMoney.ToCents(monthly) * months)),
            SettlementStatus = months == Year ? "ready_for_settlement" : "accruing",
        };
        return Task.FromResult(agreement);
    }

    private static JsonElement DefaultTiers() => JsonSerializer.Deserialize<JsonElement>(SbcJson.ArrayOf(
    [
        Tier(100_000m, 2.5m),
        Tier(250_000m, 4m),
        Tier(500_000m, 6m),
    ]).ToJsonString());

    private static JsonObject Tier(decimal minVolume, decimal rate) => new() { ["min_volume"] = minVolume, ["rate_pct"] = rate };
}
