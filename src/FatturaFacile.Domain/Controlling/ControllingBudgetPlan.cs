// <copyright file="ControllingBudgetPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Controlling;

/// <summary>A budget, rolling forecast or scenario of one fiscal year (Laravel "controlling_budget_plans").</summary>
public sealed class ControllingBudgetPlan : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique in the tenant.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the fiscal year.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the type: annual_budget, rolling_forecast or what_if_scenario.</summary>
    public string PlanType { get; set; } = "annual_budget";

    /// <summary>Gets or sets the version among the plans of the same year and type.</summary>
    public int VersionNumber { get; set; } = 1;

    /// <summary>Gets or sets the plan this one was cloned or forecast from.</summary>
    public Guid? ParentPlanId { get; set; }

    /// <summary>Gets or sets the last closed month of a rolling forecast.</summary>
    public int? CutoffMonth { get; set; }

    /// <summary>Gets or sets the status: draft, submitted, approved, locked or archived.</summary>
    public string Status { get; set; } = "draft";

    /// <summary>Gets or sets the currency.</summary>
    public string CurrencyCode { get; set; } = "EUR";

    /// <summary>Gets or sets the user who approved the plan.</summary>
    public Guid? ApprovedBy { get; set; }

    /// <summary>Gets or sets when the plan was approved.</summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
