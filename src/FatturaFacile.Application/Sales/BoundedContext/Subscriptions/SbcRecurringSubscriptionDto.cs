// <copyright file="SbcRecurringSubscriptionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.BoundedContext.Subscriptions;

/// <summary>
/// A recurring subscription, as the sales bounded context API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant that owns the record.</param>
/// <param name="DossierId">The dossier identifier.</param>
/// <param name="ContractCode">The contract code.</param>
/// <param name="PlanName">The plan name.</param>
/// <param name="BillingCycle">The billing cycle.</param>
/// <param name="Currency">The currency.</param>
/// <param name="BaseRecurringAmount">The base recurring amount.</param>
/// <param name="ProRataAdjustmentAmount">The pro rata adjustment amount.</param>
/// <param name="IndexationType">The indexation type.</param>
/// <param name="LastIndexRatePct">The last index rate percentage.</param>
/// <param name="RevaluedAmount">The revalued amount.</param>
/// <param name="MrrAmount">The MRR amount.</param>
/// <param name="ArrAmount">The ARR amount.</param>
/// <param name="LifecycleStatus">The lifecycle status.</param>
/// <param name="ChurnReason">The churn reason.</param>
/// <param name="NextBillingDate">The next billing date.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The time of the last change.</param>
public sealed record SbcRecurringSubscriptionDto(
    Guid Id,
    Guid? TenantId,
    Guid? DossierId,
    string ContractCode,
    string PlanName,
    string BillingCycle,
    string Currency,
    [property: FixedScaleDecimal(2)] decimal BaseRecurringAmount,
    [property: FixedScaleDecimal(2)] decimal ProRataAdjustmentAmount,
    string IndexationType,
    [property: FixedScaleDecimal(3)] decimal LastIndexRatePct,
    [property: FixedScaleDecimal(2)] decimal RevaluedAmount,
    [property: FixedScaleDecimal(2)] decimal MrrAmount,
    [property: FixedScaleDecimal(2)] decimal ArrAmount,
    string LifecycleStatus,
    string? ChurnReason,
    DateOnly? NextBillingDate,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
