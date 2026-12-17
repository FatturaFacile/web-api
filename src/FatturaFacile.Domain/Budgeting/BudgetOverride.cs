// <copyright file="BudgetOverride.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Budgeting;

/// <summary>A request to spend beyond the budget: one document, or an allowance of a scope until a date.</summary>
public sealed class BudgetOverride : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the scope (see <see cref="BudgetOverrideScopes"/>).</summary>
    public string Scope { get; set; } = BudgetOverrideScopes.Document;

    /// <summary>Gets or sets the document type.</summary>
    public string? SourceType { get; set; }

    /// <summary>Gets or sets the document.</summary>
    public Guid? SourceId { get; set; }

    /// <summary>Gets or sets the document number.</summary>
    public string? SourceNumber { get; set; }

    /// <summary>Gets or sets the account.</summary>
    public Guid? AccountId { get; set; }

    /// <summary>Gets or sets the cost center.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid? ProjectId { get; set; }

    /// <summary>Gets or sets the fiscal year.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the amount asked.</summary>
    public decimal RequestedAmount { get; set; }

    /// <summary>Gets or sets the part beyond the budget at the time of the request.</summary>
    public decimal ShortfallAmount { get; set; }

    /// <summary>Gets or sets the approved amount.</summary>
    public decimal? ApprovedAmount { get; set; }

    /// <summary>Gets or sets the part already used.</summary>
    public decimal ConsumedAmount { get; set; }

    /// <summary>Gets or sets the reason.</summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>Gets or sets the status (see <see cref="BudgetOverrideStatuses"/>).</summary>
    public string Status { get; set; } = BudgetOverrideStatuses.Pending;

    /// <summary>Gets or sets the requester.</summary>
    public Guid? RequestedBy { get; set; }

    /// <summary>Gets or sets who decided.</summary>
    public Guid? DecidedBy { get; set; }

    /// <summary>Gets or sets when it was decided.</summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>Gets or sets the comment of the decision.</summary>
    public string? DecisionComment { get; set; }

    /// <summary>Gets or sets the last day it can be used.</summary>
    public DateOnly? ValidUntil { get; set; }

    /// <inheritdoc/>
    public int LockVersion { get; }

    /// <summary>Gets what the approval still covers.</summary>
    public decimal RemainingAmount => Math.Max(0m, (ApprovedAmount ?? 0m) - ConsumedAmount);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
