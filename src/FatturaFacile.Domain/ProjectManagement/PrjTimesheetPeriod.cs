// <copyright file="PrjTimesheetPeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>The project hours of one person in one ISO week.</summary>
public sealed class PrjTimesheetPeriod : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the person who logged the week.</summary>
    public Guid EmployeeUserId { get; set; }

    /// <summary>Gets or sets the ISO week, such as 2026-W49.</summary>
    public string WeekIso { get; set; } = string.Empty;

    /// <summary>Gets or sets the Monday of the week.</summary>
    public DateOnly StartDate { get; set; }

    /// <summary>Gets or sets the Sunday of the week.</summary>
    public DateOnly EndDate { get; set; }

    /// <summary>Gets or sets the logged hours.</summary>
    public decimal TotalLoggedHours { get; set; }

    /// <summary>Gets or sets the billable hours.</summary>
    public decimal BillableHours { get; set; }

    /// <summary>Gets or sets the non billable hours.</summary>
    public decimal NonBillableHours { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = PrjTimesheetVocabulary.Draft;

    /// <summary>Gets or sets when the week was submitted.</summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>Gets or sets the line manager of the submission.</summary>
    public Guid? LineManagerId { get; set; }

    /// <summary>Gets or sets who approved the week as line manager.</summary>
    public Guid? LineManagerApprovedBy { get; set; }

    /// <summary>Gets or sets when the line manager approved.</summary>
    public DateTime? LineManagerApprovedAt { get; set; }

    /// <summary>Gets or sets who sent the week back.</summary>
    public Guid? RejectedBy { get; set; }

    /// <summary>Gets or sets when the week was sent back.</summary>
    public DateTime? RejectedAt { get; set; }

    /// <summary>Gets or sets why the week was sent back.</summary>
    public string? RejectionReason { get; set; }

    /// <summary>Gets or sets the clocked hours compared at submission.</summary>
    public decimal? AttendanceHours { get; set; }

    /// <summary>Gets or sets the clocked hours less the logged hours.</summary>
    public decimal? AttendanceDeltaHours { get; set; }

    /// <summary>Gets or sets the outcome of the comparison.</summary>
    public string? AttendanceStatus { get; set; }

    /// <summary>Gets or sets the explanation of the difference.</summary>
    public string? DiscrepancyNote { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
