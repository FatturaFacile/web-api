// <copyright file="PrjEvmSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>The earned value figures of a project on a day, kept to chart the trend of CPI and SPI. One per project and day.</summary>
public sealed class PrjEvmSnapshot : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the day.</summary>
    public DateOnly SnapshotDate { get; set; }

    /// <summary>Gets or sets the actual percent complete.</summary>
    public decimal PercentComplete { get; set; }

    /// <summary>Gets or sets the planned percent complete.</summary>
    public decimal PlannedPercentComplete { get; set; }

    /// <summary>Gets or sets the budget at completion.</summary>
    public decimal BudgetAtCompletion { get; set; }

    /// <summary>Gets or sets the planned value.</summary>
    public decimal PlannedValue { get; set; }

    /// <summary>Gets or sets the earned value.</summary>
    public decimal EarnedValue { get; set; }

    /// <summary>Gets or sets the actual cost.</summary>
    public decimal ActualCost { get; set; }

    /// <summary>Gets or sets the cost variance.</summary>
    public decimal CostVariance { get; set; }

    /// <summary>Gets or sets the schedule variance.</summary>
    public decimal ScheduleVariance { get; set; }

    /// <summary>Gets or sets the cost performance index; null while undefined.</summary>
    public decimal? CostPerformanceIndex { get; set; }

    /// <summary>Gets or sets the schedule performance index; null while undefined.</summary>
    public decimal? SchedulePerformanceIndex { get; set; }

    /// <summary>Gets or sets the estimate at completion.</summary>
    public decimal EstimateAtCompletion { get; set; }

    /// <summary>Gets or sets the estimate to complete.</summary>
    public decimal EstimateToComplete { get; set; }

    /// <summary>Gets or sets the variance at completion.</summary>
    public decimal VarianceAtCompletion { get; set; }

    /// <summary>Gets or sets the health: green, yellow or red.</summary>
    public string HealthStatus { get; set; } = "green";

    /// <summary>Gets or sets who computed the snapshot.</summary>
    public Guid? CalculatedBy { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
