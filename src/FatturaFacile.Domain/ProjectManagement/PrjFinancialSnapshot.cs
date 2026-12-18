// <copyright file="PrjFinancialSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>The financial and earned value figures of a project, or of one of its WBS nodes, on a day (profitability and EVM, Mod 082). One per project or node and day.</summary>
public sealed class PrjFinancialSnapshot : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the task (WBS node); none for the project.</summary>
    public Guid? WbsNodeId { get; set; }

    /// <summary>Gets or sets the day.</summary>
    public DateOnly SnapshotDate { get; set; }

    /// <summary>Gets or sets the currency of the project.</summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the budget at completion (BAC).</summary>
    public decimal BudgetAtCompletion { get; set; }

    /// <summary>Gets or sets the planned value (PV).</summary>
    public decimal PlannedValue { get; set; }

    /// <summary>Gets or sets the earned value (EV).</summary>
    public decimal EarnedValue { get; set; }

    /// <summary>Gets or sets the actual cost (AC).</summary>
    public decimal ActualCost { get; set; }

    /// <summary>Gets or sets the committed cost.</summary>
    public decimal CommittedCost { get; set; }

    /// <summary>Gets or sets the cost variance (CV).</summary>
    public decimal CostVariance { get; set; }

    /// <summary>Gets or sets the schedule variance (SV).</summary>
    public decimal ScheduleVariance { get; set; }

    /// <summary>Gets or sets the cost performance index (CPI); null while undefined.</summary>
    public decimal? CostPerformanceIndex { get; set; }

    /// <summary>Gets or sets the schedule performance index (SPI); null while undefined.</summary>
    public decimal? SchedulePerformanceIndex { get; set; }

    /// <summary>Gets or sets the estimate at completion (EAC).</summary>
    public decimal EstimateAtCompletion { get; set; }

    /// <summary>Gets or sets the estimate to complete (ETC).</summary>
    public decimal EstimateToComplete { get; set; }

    /// <summary>Gets or sets the variance at completion (VAC).</summary>
    public decimal VarianceAtCompletion { get; set; }

    /// <summary>Gets or sets the share of the budget spent; null without budget.</summary>
    public decimal? BudgetAbsorptionPercent { get; set; }

    /// <summary>Gets or sets the recognized revenue.</summary>
    public decimal RecognizedRevenue { get; set; }

    /// <summary>Gets or sets the gross margin.</summary>
    public decimal GrossMarginAmount { get; set; }

    /// <summary>Gets or sets the gross margin in percent; null without revenue.</summary>
    public decimal? GrossMarginPercent { get; set; }

    /// <summary>Gets or sets the manual estimate to complete that replaced the formula.</summary>
    public decimal? ManualEtcOverride { get; set; }

    /// <summary>Gets or sets what caused the snapshot.</summary>
    public string SnapshotTrigger { get; set; } = "manual";

    /// <summary>Gets or sets the version of the formulas.</summary>
    public string CalculationVersion { get; set; } = "1.0";

    /// <summary>Gets or sets the reconciliation with the statutory valuation, as JSON.</summary>
    public string? Reconciliation { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
