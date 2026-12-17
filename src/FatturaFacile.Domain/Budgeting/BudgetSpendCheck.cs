// <copyright file="BudgetSpendCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Budgeting;

/// <summary>A spend control that did not simply pass: a warning, a block, or a block lifted by an override.</summary>
public sealed class BudgetSpendCheck : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the document type.</summary>
    public string SourceType { get; set; } = BudgetSourceTypes.Requisition;

    /// <summary>Gets or sets the document.</summary>
    public Guid? SourceId { get; set; }

    /// <summary>Gets or sets the document number.</summary>
    public string? SourceNumber { get; set; }

    /// <summary>Gets or sets the stage.</summary>
    public string Stage { get; set; } = BudgetSpendStages.Submit;

    /// <summary>Gets or sets the outcome (see <see cref="BudgetSpendOutcomes"/>).</summary>
    public string Outcome { get; set; } = BudgetSpendOutcomes.Warning;

    /// <summary>Gets or sets the rule applied.</summary>
    public Guid? RuleId { get; set; }

    /// <summary>Gets or sets the override that lifted the block.</summary>
    public Guid? OverrideId { get; set; }

    /// <summary>Gets or sets the account.</summary>
    public Guid? AccountId { get; set; }

    /// <summary>Gets or sets the cost center.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid? ProjectId { get; set; }

    /// <summary>Gets or sets the fiscal year.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the budget at the time.</summary>
    public decimal BudgetAmount { get; set; }

    /// <summary>Gets or sets the actual costs at the time.</summary>
    public decimal ActualAmount { get; set; }

    /// <summary>Gets or sets the open commitments at the time.</summary>
    public decimal CommittedAmount { get; set; }

    /// <summary>Gets or sets the amount asked.</summary>
    public decimal RequestedAmount { get; set; }

    /// <summary>Gets or sets the available budget at the time.</summary>
    public decimal AvailableAmount { get; set; }

    /// <summary>Gets or sets the projected utilization percentage.</summary>
    public decimal? ProjectedPercent { get; set; }

    /// <summary>Gets or sets who asked.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Gets or sets the message shown.</summary>
    public string? Message { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
