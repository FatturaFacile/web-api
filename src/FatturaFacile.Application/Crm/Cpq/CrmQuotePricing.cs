// <copyright file="CrmQuotePricing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>
/// Prices a quote: the best pricing rule (highest discount, then lowest priority number) applies, the sales person may add
/// a discount, and the total discount selects the approver role from the thresholds.
/// </summary>
/// <param name="rules">The rules.</param>
/// <param name="thresholds">The thresholds.</param>
/// <param name="partners">The partners.</param>
/// <param name="tiers">The partner tiers.</param>
/// <param name="configurations">The product configurations.</param>
/// <param name="clock">The clock.</param>
public sealed class CrmQuotePricing(
    IRepository<CrmPricingRule> rules,
    IRepository<CrmDiscountThreshold> thresholds,
    IRepository<CrmPartner> partners,
    IRepository<CrmPartnerTier> tiers,
    ICrmProductConfigurationLookup configurations,
    IDateTimeProvider clock)
{
    /// <summary>Computes the price.</summary>
    /// <param name="input">What is priced.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The price.</returns>
    /// <exception cref="FieldRuleViolationException">The configuration or the price is missing.</exception>
    public Task<CrmQuotePreviewDto> PriceAsync(CrmQuoteInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return PriceCoreAsync(input, cancellationToken);
    }

    private static decimal Truncate(decimal value) => Math.Round(value, 4, MidpointRounding.ToZero);

    private static bool Applies(CrmPricingRule rule, decimal quantity, string? tierCode, DateOnly today)
    {
        var reached = rule.MinQuantity <= quantity;
        var tier = rule.PartnerTierCode is null || string.Equals(rule.PartnerTierCode, tierCode, StringComparison.Ordinal);
        var started = rule.ValidFrom is null || rule.ValidFrom <= today;
        var running = rule.ValidTo is null || rule.ValidTo >= today;
        return reached && tier && started && running;
    }

    private async Task<(decimal Quantity, decimal UnitPrice, string Currency)> BaseAsync(CrmQuoteInput input, CancellationToken cancellationToken)
    {
        if (input.ProductConfigurationId is not { } id)
        {
            var price = input.UnitPrice ?? throw new FieldRuleViolationException("crm_quote_price_required", "unit_price", "Enter a unit price.");
            return (input.Quantity ?? 1m, price, input.Currency ?? "EUR");
        }

        var configuration = await configurations.FindQuotableAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw new FieldRuleViolationException("crm_product_configuration_unavailable", "product_configuration_id", "The product configuration does not exist or is not ready to be quoted.");
        var unit = configuration.Quantity > 0m ? Truncate(configuration.TotalNet / configuration.Quantity) : configuration.TotalNet;
        return (input.Quantity ?? configuration.Quantity, unit, configuration.Currency);
    }

    private async Task<CrmQuotePreviewDto> PriceCoreAsync(CrmQuoteInput input, CancellationToken cancellationToken)
    {
        var (quantity, unitPrice, currency) = await BaseAsync(input, cancellationToken).ConfigureAwait(false);
        string? tierCode = null;
        if (input.PartnerId is { } partnerId
            && await partners.GetByIdAsync(partnerId, cancellationToken).ConfigureAwait(false) is { TierId: { } tierId })
        {
            tierCode = (await tiers.GetByIdAsync(tierId, cancellationToken).ConfigureAwait(false))?.Code;
        }

        var today = DateOnly.FromDateTime(clock.UtcNow);
        var active = await rules.ListAsync(r => r.IsActive, cancellationToken).ConfigureAwait(false);
        var rule = active
            .Where(r => Applies(r, quantity, tierCode, today))
            .OrderByDescending(r => r.DiscountPercent)
            .ThenBy(r => r.Priority)
            .FirstOrDefault();
        var ruleDiscount = rule?.DiscountPercent ?? 0m;
        var extra = Math.Round(input.ExtraDiscountPercent ?? 0m, 2, MidpointRounding.AwayFromZero);
        var total = Math.Min(ruleDiscount + extra, 100m);
        var gross = Truncate(quantity * unitPrice);
        var net = Math.Round(gross - Truncate(gross * total / 100m), 2, MidpointRounding.AwayFromZero);
        var reached = (await thresholds.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false))
            .Where(t => t.FromDiscountPercent <= total)
            .OrderByDescending(t => t.FromDiscountPercent)
            .FirstOrDefault();
        return new CrmQuotePreviewDto(quantity, unitPrice, currency, ruleDiscount, extra, total, net, reached?.ApproverRole);
    }
}
