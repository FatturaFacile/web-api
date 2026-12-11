// <copyright file="CreateSubscriptionPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Plans;

/// <summary>
/// Creates a plan with its price tiers and features: flat, per seat, tiered (graduated), volume or metered pricing, with trial, setup
/// fee, VAT rate, renewal increase and ledger accounts.
/// </summary>
public sealed record CreateSubscriptionPlanCommand : ICommand<PlanDto>, ITransactionalRequest
{
    /// <summary>Gets the code, unique in the company.</summary>
    public Optional<string?> PlanCode { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the product of the plan; products are not ported yet, so only null is accepted.</summary>
    public Optional<Guid?> ProductId { get; init; }

    /// <summary>Gets the billing interval.</summary>
    public Optional<string?> BillingInterval { get; init; }

    /// <summary>Gets the number of intervals of a billing period (1 to 12).</summary>
    public Optional<int?> IntervalCount { get; init; }

    /// <summary>Gets how the periods are aligned.</summary>
    public Optional<string?> BillingAlignment { get; init; }

    /// <summary>Gets the pricing model.</summary>
    public Optional<string?> PricingModel { get; init; }

    /// <summary>Gets the currency (three characters).</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the setup fee.</summary>
    public Optional<decimal?> SetupFee { get; init; }

    /// <summary>Gets the base price of a period.</summary>
    public Optional<decimal?> BasePrice { get; init; }

    /// <summary>Gets the VAT rate of the next invoices.</summary>
    public Optional<decimal?> TaxRate { get; init; }

    /// <summary>Gets the days of the free trial.</summary>
    public Optional<int?> TrialPeriodDays { get; init; }

    /// <summary>Gets the billing cycles a subscription commits to.</summary>
    public Optional<int?> MinCommitmentCycles { get; init; }

    /// <summary>Gets the price increase of a renewal, in percent.</summary>
    public Optional<decimal?> RenewalPriceIncreasePercent { get; init; }

    /// <summary>Gets the revenue account.</summary>
    public Optional<Guid?> RevenueAccountId { get; init; }

    /// <summary>Gets the deferred revenue account.</summary>
    public Optional<Guid?> DeferredRevenueAccountId { get; init; }

    /// <summary>Gets the price tiers.</summary>
    public Optional<IReadOnlyList<PlanTierInput>?> Tiers { get; init; }

    /// <summary>Gets the features.</summary>
    public Optional<IReadOnlyList<PlanFeatureInput>?> Features { get; init; }

    /// <summary>Gets the translations of the plan, as JSON.</summary>
    public Optional<string?> Translations { get; init; }

    /// <summary>Gets the free metadata of the plan, as JSON.</summary>
    public Optional<string?> Metadata { get; init; }
}
