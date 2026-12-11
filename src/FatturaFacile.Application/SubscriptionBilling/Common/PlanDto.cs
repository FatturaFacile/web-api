// <copyright file="PlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// A subscription plan with its price tiers and features.
/// </summary>
/// <param name="Id">The plan.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="PlanCode">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Description">The description.</param>
/// <param name="BillingInterval">The billing interval.</param>
/// <param name="IntervalCount">The number of intervals of a billing period.</param>
/// <param name="BillingAlignment">How the periods are aligned.</param>
/// <param name="PricingModel">The pricing model.</param>
/// <param name="Currency">The currency.</param>
/// <param name="SetupFee">The setup fee.</param>
/// <param name="BasePrice">The base price of a period.</param>
/// <param name="TaxRate">The VAT rate of the next invoices.</param>
/// <param name="TrialPeriodDays">The days of the free trial.</param>
/// <param name="RenewalPriceIncreasePercent">The price increase of a renewal, in percent.</param>
/// <param name="RevenueAccountId">The revenue account.</param>
/// <param name="DeferredRevenueAccountId">The deferred revenue account.</param>
/// <param name="IsActive">Whether new subscriptions can use the plan.</param>
/// <param name="Tiers">The price tiers, in ladder order.</param>
/// <param name="Features">The features.</param>
/// <param name="CreatedAt">When the plan was created.</param>
public sealed record PlanDto(
    Guid Id,
    Guid? TenantId,
    string PlanCode,
    string Name,
    string? Description,
    string BillingInterval,
    int IntervalCount,
    string BillingAlignment,
    string PricingModel,
    string Currency,
    decimal SetupFee,
    decimal BasePrice,
    decimal? TaxRate,
    int TrialPeriodDays,
    decimal RenewalPriceIncreasePercent,
    Guid? RevenueAccountId,
    Guid? DeferredRevenueAccountId,
    bool IsActive,
    IReadOnlyList<PlanTierDto> Tiers,
    IReadOnlyList<PlanFeatureDto> Features,
    DateTime? CreatedAt);
