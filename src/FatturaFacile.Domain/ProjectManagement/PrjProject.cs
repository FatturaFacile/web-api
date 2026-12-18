// <copyright file="PrjProject.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>A project ("commessa") of a company (table "prj_projects").</summary>
public sealed class PrjProject : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the number, unique in the company.</summary>
    public string ProjectNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid ContactId { get; set; }

    /// <summary>Gets or sets the parent project.</summary>
    public Guid? ParentProjectId { get; set; }

    /// <summary>Gets or sets the cost center.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the project manager.</summary>
    public Guid ProjectManagerUserId { get; set; }

    /// <summary>Gets or sets the project type.</summary>
    public string ProjectType { get; set; } = string.Empty;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = PrjVocabulary.Draft;

    /// <summary>Gets or sets the billing method.</summary>
    public string BillingMethod { get; set; } = string.Empty;

    /// <summary>Gets or sets the revenue recognition method.</summary>
    public string? RevenueRecognitionMethod { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the contract value.</summary>
    public decimal ContractValue { get; set; }

    /// <summary>Gets or sets the progress from 0 to 100.</summary>
    public decimal ProgressPercentage { get; set; }

    /// <summary>Gets or sets the health.</summary>
    public string HealthStatus { get; set; } = "green";

    /// <summary>Gets or sets the CUP code.</summary>
    public string? CupCode { get; set; }

    /// <summary>Gets or sets the CIG code.</summary>
    public string? CigCode { get; set; }

    /// <summary>Gets or sets the FatturaPA block of the CUP and CIG codes.</summary>
    public string SdiReferenceBlock { get; set; } = "contract";

    /// <summary>Gets or sets the industry.</summary>
    public string SectorType { get; set; } = "general";

    /// <summary>Gets or sets the Monday to Sunday working-day flags.</summary>
    public string WorkingDaysMask { get; set; } = "1111100";

    /// <summary>Gets or sets the non working dates as a JSON array of "yyyy-MM-dd".</summary>
    public string? NonWorkingDates { get; set; }

    /// <summary>Gets or sets a value indicating whether the plan is scheduled automatically.</summary>
    public bool AutoSchedule { get; set; } = true;

    /// <summary>Gets or sets the target margin percentage.</summary>
    public decimal? TargetMarginPercent { get; set; }

    /// <summary>Gets or sets the planned start.</summary>
    public DateOnly PlannedStartDate { get; set; }

    /// <summary>Gets or sets the planned end.</summary>
    public DateOnly PlannedEndDate { get; set; }

    /// <summary>Gets or sets the actual start.</summary>
    public DateOnly? ActualStartDate { get; set; }

    /// <summary>Gets or sets the actual end.</summary>
    public DateOnly? ActualEndDate { get; set; }

    /// <summary>Gets or sets the baseline start.</summary>
    public DateOnly? BaselineStartDate { get; set; }

    /// <summary>Gets or sets the baseline end.</summary>
    public DateOnly? BaselineEndDate { get; set; }

    /// <summary>Gets or sets when the schedule baseline was frozen.</summary>
    public DateTime? BaselinedAt { get; set; }

    /// <summary>Gets or sets when the project was closed.</summary>
    public DateTime? ClosedAt { get; set; }

    /// <summary>Gets or sets who closed the project.</summary>
    public Guid? ClosedBy { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
