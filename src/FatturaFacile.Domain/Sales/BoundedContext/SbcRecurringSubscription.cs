// <copyright file="SbcRecurringSubscription.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales.BoundedContext;

#pragma warning disable RCS1085 // The backing fields are assigned by the domain methods while the properties stay init-only.

/// <summary>
/// A recurring subscription of the sales bounded context (table "sbc_recurring_subscriptions").
/// </summary>
public sealed class SbcRecurringSubscription : BaseEnterpriseEntity, ITenantEntity
{

    private decimal _arrAmount;
    private string? _churnReason;
    private decimal _lastIndexRatePct;
    private string _lifecycleStatus = string.Empty;
    private decimal _mrrAmount;
    private decimal _proRataAdjustmentAmount;
    private decimal _revaluedAmount;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Guid? DossierId { get; init; }

    /// <summary>
    /// Gets the contract code.
    /// </summary>
    public string ContractCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets the plan name.
    /// </summary>
    public string PlanName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the billing cycle.
    /// </summary>
    public string BillingCycle { get; init; } = string.Empty;

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>
    /// Gets the base recurring amount.
    /// </summary>
    public decimal BaseRecurringAmount { get; init; }

    /// <summary>
    /// Gets the pro rata adjustment amount.
    /// </summary>
    public decimal ProRataAdjustmentAmount
    {
        get => _proRataAdjustmentAmount;
        init => _proRataAdjustmentAmount = value;
    }

    /// <summary>
    /// Gets the indexation type.
    /// </summary>
    public string IndexationType { get; init; } = string.Empty;

    /// <summary>
    /// Gets the last index rate percentage.
    /// </summary>
    public decimal LastIndexRatePct
    {
        get => _lastIndexRatePct;
        init => _lastIndexRatePct = value;
    }

    /// <summary>
    /// Gets the revalued amount.
    /// </summary>
    public decimal RevaluedAmount
    {
        get => _revaluedAmount;
        init => _revaluedAmount = value;
    }

    /// <summary>
    /// Gets the MRR amount.
    /// </summary>
    public decimal MrrAmount
    {
        get => _mrrAmount;
        init => _mrrAmount = value;
    }

    /// <summary>
    /// Gets the ARR amount.
    /// </summary>
    public decimal ArrAmount
    {
        get => _arrAmount;
        init => _arrAmount = value;
    }

    /// <summary>
    /// Gets the lifecycle status.
    /// </summary>
    public string LifecycleStatus
    {
        get => _lifecycleStatus;
        init => _lifecycleStatus = value;
    }

    /// <summary>
    /// Gets the churn reason.
    /// </summary>
    public string? ChurnReason
    {
        get => _churnReason;
        init => _churnReason = value;
    }

    /// <summary>
    /// Gets the next billing date.
    /// </summary>
    public DateOnly? NextBillingDate { get; init; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Applies a lifecycle transition: the new amounts and the new status.
    /// </summary>
    /// <param name="revalued">The revalued recurring amount.</param>
    /// <param name="proRata">The pro-rata adjustment.</param>
    /// <param name="indexRate">The last index rate, in percent.</param>
    /// <param name="mrr">The monthly recurring revenue.</param>
    /// <param name="status">The new lifecycle status.</param>
    /// <param name="churnReason">The churn reason, when the subscription is cancelled.</param>
    public void ApplyTransition(decimal revalued, decimal proRata, decimal indexRate, decimal mrr, string status, string? churnReason)
    {
        _revaluedAmount = revalued;
        _proRataAdjustmentAmount = proRata;
        _lastIndexRatePct = indexRate;
        _mrrAmount = mrr;
        _arrAmount = Math.Round(mrr * 12m, 2, MidpointRounding.AwayFromZero);
        _lifecycleStatus = status;
        _churnReason = churnReason ?? _churnReason;
    }
}
