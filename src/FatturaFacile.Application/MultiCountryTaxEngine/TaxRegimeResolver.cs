// <copyright file="TaxRegimeResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MultiCountryTaxEngine;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Resolves the regime, the rate and the amounts of a supply.</summary>
/// <param name="jurisdictions">The jurisdictions.</param>
/// <param name="rates">The rates.</param>
/// <param name="rules">The rule matrix.</param>
/// <param name="numbers">The number check.</param>
public sealed class TaxRegimeResolver(
    IRepository<TaxJurisdiction> jurisdictions,
    IRepository<TaxJurisdictionRate> rates,
    IRepository<TaxMatrixRule> rules,
    VatNumberCheck numbers)
{
    private const string Notice = "TAX_ENGINE.NOTICE.";
    private const decimal IossConsignmentLimit = 150m;
    private const decimal MailOrderThresholdChf = 100_000m;
    private const decimal DistanceSalesThresholdEur = 10_000m;

    /// <summary>Resolves a validated supply.</summary>
    /// <param name="supply">The supply.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resolution.</returns>
    public Task<TaxResolutionDto> ResolveAsync(TaxSupplyCommand supply, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supply);
        return ResolveCoreAsync(supply, cancellationToken);
    }

    private static string BuyerGroup(string seller, string buyer, TaxJurisdiction? buyerJurisdiction)
    {
        if (string.Equals(seller, buyer, StringComparison.Ordinal))
        {
            return MultiCountryBuyerGroups.Domestic;
        }

        if (string.Equals(buyer, "CH", StringComparison.Ordinal))
        {
            return MultiCountryBuyerGroups.Switzerland;
        }

        return buyerJurisdiction is { IsEuMember: true } ? MultiCountryBuyerGroups.Eu : MultiCountryBuyerGroups.ExtraEu;
    }

    // A rule with a threshold applies only once the yearly sales in that currency reach it.
    private static bool ThresholdReached(TaxMatrixRule rule, TaxSupplyCommand supply)
    {
        if (rule.ThresholdAmount is not { } threshold)
        {
            return true;
        }

        return string.Equals(rule.ThresholdCurrency, "CHF", StringComparison.OrdinalIgnoreCase)
            ? (supply.ChMailOrderSalesYtdChf ?? 0m) >= threshold
            : supply.OssRegistered == true || (supply.EuDistanceSalesYtdEur ?? 0m) >= threshold;
    }

    private async Task<TaxResolutionDto> ResolveCoreAsync(TaxSupplyCommand supply, CancellationToken cancellationToken)
    {
        var seller = supply.SellerCountry!.ToUpperInvariant();
        var buyer = supply.BuyerCountry!.ToUpperInvariant();
        var found = await jurisdictions.ListAsync(j => j.CountryCode == seller || j.CountryCode == buyer, cancellationToken).ConfigureAwait(false);
        var sellerJurisdiction = found.FirstOrDefault(j => string.Equals(j.CountryCode, seller, StringComparison.Ordinal));
        var buyerJurisdiction = found.FirstOrDefault(j => string.Equals(j.CountryCode, buyer, StringComparison.Ordinal));

        VatValidationDto? validation = null;
        var status = VatValidationStatuses.NotApplicable;
        if (!string.IsNullOrEmpty(supply.BuyerVatNumber) && string.Equals(supply.BuyerType, MultiCountryBuyerTypes.Business, StringComparison.Ordinal))
        {
            validation = await numbers.CheckAsync(buyer, supply.BuyerVatNumber, cancellationToken).ConfigureAwait(false);
            status = validation.IsValid ? VatValidationStatuses.Valid : VatValidationStatuses.Invalid;
        }

        var consumer = string.Equals(supply.BuyerType, MultiCountryBuyerTypes.Consumer, StringComparison.Ordinal);
        var goods = string.Equals(supply.ProductCategory, MultiCountryProductCategories.Goods, StringComparison.Ordinal);
        var outcome = new Outcome(MultiCountryRegimes.Domestic, seller);

        if (sellerJurisdiction is { IsEuMember: false } && buyerJurisdiction is { IsEuMember: true }
            && consumer && goods && supply.NetAmount <= IossConsignmentLimit && supply.IossRegistered == true)
        {
            outcome = new Outcome(MultiCountryRegimes.Ioss, buyer) { LegalNoticeKey = Notice + "OSS_DESTINATION_VAT" };
        }
        else if (!string.Equals(seller, "CH", StringComparison.Ordinal) && string.Equals(buyer, "CH", StringComparison.Ordinal)
            && consumer && goods && (supply.ChMailOrderSalesYtdChf ?? 0m) >= MailOrderThresholdChf)
        {
            outcome = new Outcome(MultiCountryRegimes.SwissMailOrder, buyer) { LegalNoticeKey = Notice + "CH_MAIL_ORDER_100K" };
        }
        else if (!string.Equals(seller, buyer, StringComparison.Ordinal)
            && sellerJurisdiction is { IsEuMember: true } && buyerJurisdiction is { IsEuMember: true } && consumer)
        {
            outcome = (supply.EuDistanceSalesYtdEur ?? 0m) >= DistanceSalesThresholdEur || supply.OssRegistered == true
                ? new Outcome(MultiCountryRegimes.Oss, buyer) { LegalNoticeKey = Notice + "OSS_DESTINATION_VAT" }
                : outcome;
        }
        else
        {
            var rule = await MatchAsync(supply, seller, buyer, BuyerGroup(seller, buyer, buyerJurisdiction), status, cancellationToken).ConfigureAwait(false);
            if (rule is not null)
            {
                outcome = new Outcome(rule.Regime, string.Equals(rule.Regime, MultiCountryRegimes.Oss, StringComparison.Ordinal) ? buyer : seller)
                {
                    ZeroRateType = rule.RateType is "zero_rated" or "exempt" ? rule.RateType : null,
                    Category = rule.Uncl5305CategoryCode,
                    NaturaIvaCode = rule.NaturaIvaCode,
                    VatexCode = rule.VatexCode,
                    ExemptionReasonKey = rule.ExemptionReasonKey,
                    LegalNoticeKey = rule.LegalNoticeKey,
                };
            }
        }

        return await BuildAsync(supply, outcome, validation, cancellationToken).ConfigureAwait(false);
    }

    private async Task<TaxMatrixRule?> MatchAsync(TaxSupplyCommand supply, string seller, string buyer, string group, string status, CancellationToken cancellationToken)
    {
        var day = supply.SupplyDate!.Value;
        var type = supply.BuyerType!;
        var category = supply.ProductCategory!;
        var candidates = await rules
            .ListAsync(
                r => r.IsActive && r.SellerCountry == seller && r.ValidFrom <= day && (r.ValidTo == null || r.ValidTo >= day)
                    && (r.BuyerCountry == buyer || (r.BuyerCountry == null && r.BuyerCountryGroup == group))
                    && (r.BuyerType == type || r.BuyerType == "ANY")
                    && (r.VatValidationStatus == status || r.VatValidationStatus == "ANY")
                    && (r.ProductCategory == category || r.ProductCategory == "ANY"),
                cancellationToken)
            .ConfigureAwait(false);

        // At the same priority a rule of the company wins over the shared one.
        return candidates
            .Where(r => ThresholdReached(r, supply))
            .OrderBy(r => r.Priority)
            .ThenBy(r => r.TenantId is null)
            .ThenByDescending(r => r.ValidFrom)
            .ThenBy(r => r.Id)
            .FirstOrDefault();
    }

    private async Task<TaxResolutionDto> BuildAsync(TaxSupplyCommand supply, Outcome outcome, VatValidationDto? validation, CancellationToken cancellationToken)
    {
        var day = supply.SupplyDate!.Value;
        var rateType = outcome.ZeroRateType ?? (string.IsNullOrEmpty(supply.RateType) ? "standard" : supply.RateType);
        var percentage = 0m;
        string? legalReference = null;
        if (outcome.ZeroRateType is null)
        {
            var rate = await RateAsync(outcome.Country, rateType, day, cancellationToken).ConfigureAwait(false);
            percentage = rate?.RatePercentage ?? 0m;
            legalReference = rate?.LegalReference;
        }

        var net = Math.Round(supply.NetAmount!.Value, 2, MidpointRounding.AwayFromZero);
        var tax = Math.Round(supply.NetAmount.Value * percentage / 100m, 2, MidpointRounding.AwayFromZero);
        return new TaxResolutionDto
        {
            Regime = outcome.Regime,
            RegimeLabelKey = "TAX_ENGINE.REGIME." + outcome.Regime,
            AppliedCountry = outcome.Country,
            RateType = rateType,
            RatePercentage = percentage,
            NetAmount = net,
            TaxAmount = tax,
            GrossAmount = net + tax,
            Uncl5305CategoryCode = outcome.Category,
            NaturaIvaCode = outcome.NaturaIvaCode,
            VatexCode = outcome.VatexCode,
            ExemptionReasonKey = outcome.ExemptionReasonKey,
            LegalNoticeKey = outcome.LegalNoticeKey,
            LegalReference = legalReference,
            SupplyDate = day,
            VatValidation = validation,
        };
    }

    private async Task<TaxJurisdictionRate?> RateAsync(string country, string rateType, DateOnly day, CancellationToken cancellationToken)
    {
        var found = await jurisdictions.ListAsync(j => j.CountryCode == country, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0)
        {
            return null;
        }

        var jurisdictionId = found[0].Id;
        var candidates = await rates
            .ListAsync(
                r => r.JurisdictionId == jurisdictionId && r.RateType == rateType && r.IsActive
                    && r.ValidFrom <= day && (r.ValidTo == null || r.ValidTo >= day),
                cancellationToken)
            .ConfigureAwait(false);
        return candidates.OrderBy(r => r.TenantId is null).ThenByDescending(r => r.ValidFrom).ThenByDescending(r => r.Id).FirstOrDefault();
    }

    private sealed record Outcome(string Regime, string Country)
    {
        public string? ZeroRateType { get; init; }

        public string Category { get; init; } = Uncl5305Categories.Standard;

        public string? NaturaIvaCode { get; init; }

        public string? VatexCode { get; init; }

        public string? ExemptionReasonKey { get; init; }

        public string? LegalNoticeKey { get; init; }
    }
}
