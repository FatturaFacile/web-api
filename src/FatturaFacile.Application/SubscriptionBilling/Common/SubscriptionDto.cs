// <copyright file="SubscriptionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// A subscription contract with its plan, customer name, lines and versions.
/// </summary>
/// <param name="Id">The subscription.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="SubscriptionNumber">The number.</param>
/// <param name="Name">The name.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="PlanId">The plan.</param>
/// <param name="Plan">The plan, without its tiers and features.</param>
/// <param name="PlanName">The name of the plan.</param>
/// <param name="CustomerName">The name of the customer.</param>
/// <param name="Status">The status.</param>
/// <param name="StartDate">The first day.</param>
/// <param name="TrialEndDate">The last day of the trial.</param>
/// <param name="BillingAlignment">How the periods are aligned.</param>
/// <param name="CurrentPeriodStart">The first day of the current period.</param>
/// <param name="CurrentPeriodEnd">The last day of the current period.</param>
/// <param name="NextBillingDate">The first day of the next billing; none once cancelled.</param>
/// <param name="TermEndDate">The last day of the committed term.</param>
/// <param name="ContractTermMonths">The months of the committed term.</param>
/// <param name="AutoRenew">Whether the subscription renews itself.</param>
/// <param name="RenewalNoticeDays">The days of notice before a renewal.</param>
/// <param name="CancellationNoticeDays">The days of notice to cancel.</param>
/// <param name="RenewalPriceIncreasePercent">The price increase of a renewal, in percent.</param>
/// <param name="CancelAtPeriodEnd">Whether the subscription ends with the period.</param>
/// <param name="IndexationType">The index the price follows.</param>
/// <param name="IndexationRatioPct">The share of the index change applied, in percent.</param>
/// <param name="IndexationCapPct">The cap of one adjustment, in percent.</param>
/// <param name="NextIndexationDate">The day of the next adjustment.</param>
/// <param name="CancellationType">The kind of cancellation.</param>
/// <param name="CancellationReasonCode">The code of the cancellation reason.</param>
/// <param name="CancellationReason">The cancellation reason.</param>
/// <param name="CancellationEffectiveDate">The day the cancellation takes effect.</param>
/// <param name="PausedAt">When it was paused.</param>
/// <param name="ResumeOn">The day a pause ends.</param>
/// <param name="PaymentTermsDays">The days of credit of the invoices.</param>
/// <param name="PaymentMethod">The payment method.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Mrr">The monthly recurring revenue.</param>
/// <param name="Arr">The annual recurring revenue.</param>
/// <param name="IsLocked">Whether an approval workflow holds the subscription.</param>
/// <param name="Items">The lines.</param>
/// <param name="Versions">The versions.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it last changed.</param>
public sealed record SubscriptionDto(
    Guid Id,
    Guid? TenantId,
    string SubscriptionNumber,
    string? Name,
    Guid CustomerId,
    Guid PlanId,
    PlanDto? Plan,
    string? PlanName,
    string? CustomerName,
    string Status,
    DateOnly StartDate,
    DateOnly? TrialEndDate,
    string BillingAlignment,
    DateOnly CurrentPeriodStart,
    DateOnly CurrentPeriodEnd,
    DateOnly? NextBillingDate,
    DateOnly? TermEndDate,
    int ContractTermMonths,
    bool AutoRenew,
    int RenewalNoticeDays,
    int CancellationNoticeDays,
    decimal? RenewalPriceIncreasePercent,
    bool CancelAtPeriodEnd,
    string? IndexationType,
    decimal? IndexationRatioPct,
    decimal? IndexationCapPct,
    DateOnly? NextIndexationDate,
    string? CancellationType,
    string? CancellationReasonCode,
    string? CancellationReason,
    DateOnly? CancellationEffectiveDate,
    DateTime? PausedAt,
    DateOnly? ResumeOn,
    int PaymentTermsDays,
    string PaymentMethod,
    string Currency,
    decimal Mrr,
    decimal Arr,
    bool IsLocked,
    IReadOnlyList<SubscriptionItemDto> Items,
    IReadOnlyList<SubscriptionVersionDto> Versions,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
