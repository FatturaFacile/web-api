// <copyright file="PricingTier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// One step of the price ladder of a plan (table "sub_pricing_tiers"): a quantity range, its unit price and a flat fee.
/// </summary>
public sealed class PricingTier : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PricingTier"/> class.
    /// </summary>
    /// <param name="planId">The plan.</param>
    /// <param name="tierNumber">The position in the ladder, from 1.</param>
    /// <param name="fromQuantity">The first quantity of the tier.</param>
    /// <param name="toQuantity">The last quantity of the tier, <see langword="null"/> when open-ended.</param>
    /// <param name="unitPrice">The unit price.</param>
    /// <param name="flatFee">The flat fee of the tier.</param>
    public PricingTier(Guid planId, int tierNumber, decimal fromQuantity, decimal? toQuantity, decimal unitPrice, decimal flatFee)
    {
        PlanId = planId;
        TierNumber = tierNumber;
        FromQuantity = SubscriptionMoney.Round4(fromQuantity);
        ToQuantity = toQuantity is { } to ? SubscriptionMoney.Round4(to) : null;
        UnitPrice = SubscriptionMoney.Round4(unitPrice);
        FlatFee = SubscriptionMoney.Round2(flatFee);
    }

    /// <summary>Initializes a new instance of the <see cref="PricingTier"/> class for the persistence layer.</summary>
    private PricingTier()
    {
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the plan.</summary>
    public Guid PlanId { get; }

    /// <summary>Gets the position in the ladder.</summary>
    public int TierNumber { get; }

    /// <summary>Gets the first quantity of the tier.</summary>
    public decimal FromQuantity { get; }

    /// <summary>Gets the last quantity of the tier.</summary>
    public decimal? ToQuantity { get; }

    /// <summary>Gets the unit price.</summary>
    public decimal UnitPrice { get; }

    /// <summary>Gets the flat fee.</summary>
    public decimal FlatFee { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
