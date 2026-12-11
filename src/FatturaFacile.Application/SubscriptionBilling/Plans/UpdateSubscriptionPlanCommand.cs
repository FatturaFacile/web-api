// <copyright file="UpdateSubscriptionPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Plans;

/// <summary>
/// Changes the name, description, availability, VAT rate of the next invoices, trial, renewal increase and accounts of a plan. Prices
/// and tiers do not change: a new price is a new plan. A field that is not sent stays as it is.
/// </summary>
/// <param name="PlanId">The plan.</param>
public sealed record UpdateSubscriptionPlanCommand(Guid PlanId) : ICommand<PlanDto>, ITransactionalRequest
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description; null clears it.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets whether new subscriptions can use the plan.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the VAT rate; null clears it.</summary>
    public Optional<decimal?> TaxRate { get; init; }

    /// <summary>Gets the days of the free trial.</summary>
    public Optional<int?> TrialPeriodDays { get; init; }

    /// <summary>Gets the price increase of a renewal, in percent.</summary>
    public Optional<decimal?> RenewalPriceIncreasePercent { get; init; }

    /// <summary>Gets the revenue account; null clears it.</summary>
    public Optional<Guid?> RevenueAccountId { get; init; }

    /// <summary>Gets the deferred revenue account; null clears it.</summary>
    public Optional<Guid?> DeferredRevenueAccountId { get; init; }
}
