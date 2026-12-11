// <copyright file="SubscriptionPlanTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The commercial terms a subscription plan is created with. The price model, the interval and the amounts are fixed once the plan
/// exists: a new price is a new plan.
/// </summary>
public sealed record SubscriptionPlanTerms
{
    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the billing interval, see <see cref="BillingIntervals"/>.</summary>
    public string BillingInterval { get; init; } = BillingIntervals.Monthly;

    /// <summary>Gets the number of intervals of one billing period.</summary>
    public int IntervalCount { get; init; } = 1;

    /// <summary>Gets how the periods are aligned, see <see cref="BillingAlignments"/>.</summary>
    public string BillingAlignment { get; init; } = BillingAlignments.Anniversary;

    /// <summary>Gets the pricing model, see <see cref="PricingModels"/>.</summary>
    public string PricingModel { get; init; } = PricingModels.FlatFee;

    /// <summary>Gets the currency (three characters).</summary>
    public string Currency { get; init; } = "EUR";

    /// <summary>Gets the one-off setup fee.</summary>
    public decimal SetupFee { get; init; }

    /// <summary>Gets the base price of one period.</summary>
    public decimal BasePrice { get; init; }

    /// <summary>Gets the VAT rate of the next invoices.</summary>
    public decimal? TaxRate { get; init; }

    /// <summary>Gets the days of the free trial.</summary>
    public int TrialPeriodDays { get; init; }

    /// <summary>Gets the billing cycles a subscription commits to.</summary>
    public int MinCommitmentCycles { get; init; } = 1;

    /// <summary>Gets the price increase of a renewal, in percent.</summary>
    public decimal RenewalPriceIncreasePercent { get; init; }

    /// <summary>Gets the revenue account.</summary>
    public Guid? RevenueAccountId { get; init; }

    /// <summary>Gets the deferred revenue account.</summary>
    public Guid? DeferredRevenueAccountId { get; init; }

    /// <summary>Gets the translations of the plan, as JSON.</summary>
    public string? Translations { get; init; }

    /// <summary>Gets the free metadata of the plan, as JSON.</summary>
    public string? Metadata { get; init; }
}
