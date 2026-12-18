// <copyright file="PrjTimeEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>Hours a person worked on a project on one day.</summary>
public sealed class PrjTimeEntry : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the task.</summary>
    public Guid? TaskId { get; set; }

    /// <summary>Gets or sets the person.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the role that priced the hours.</summary>
    public string? Role { get; set; }

    /// <summary>Gets or sets the day worked.</summary>
    public DateOnly WorkDate { get; set; }

    /// <summary>Gets or sets the hours.</summary>
    public decimal HoursWorked { get; set; }

    /// <summary>Gets or sets the overtime part of the hours; no surcharge is assumed.</summary>
    public decimal OvertimeHours { get; set; }

    /// <summary>Gets or sets a value indicating whether the hours are billed to the customer.</summary>
    public bool IsBillable { get; set; }

    /// <summary>Gets or sets the hourly cost.</summary>
    public decimal CostRate { get; set; }

    /// <summary>Gets or sets the hourly charge.</summary>
    public decimal ChargeRate { get; set; }

    /// <summary>Gets or sets the cost of the hours.</summary>
    public decimal TotalCost { get; set; }

    /// <summary>Gets or sets the charge of the hours.</summary>
    public decimal TotalCharge { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = PrjTimesheetVocabulary.EntryDraft;

    /// <summary>Gets or sets when the entry was submitted.</summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>Gets or sets who approved the entry for good.</summary>
    public Guid? ApprovedBy { get; set; }

    /// <summary>Gets or sets when the entry was approved.</summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>Gets or sets who rejected the entry.</summary>
    public Guid? RejectedBy { get; set; }

    /// <summary>Gets or sets when the entry was rejected.</summary>
    public DateTime? RejectedAt { get; set; }

    /// <summary>Gets or sets why the entry was rejected.</summary>
    public string? RejectionReason { get; set; }

    /// <summary>Gets or sets the booked labour cost.</summary>
    public Guid? CostEntryId { get; set; }

    /// <summary>Gets or sets the invoice that bills the hours.</summary>
    public Guid? InvoiceId { get; set; }

    /// <summary>Gets or sets what was done.</summary>
    public string? WorkSummary { get; set; }

    /// <summary>Gets or sets the weekly period, when logged through the grid.</summary>
    public Guid? TimesheetPeriodId { get; set; }

    /// <summary>Gets or sets the WBS node.</summary>
    public Guid? WbsNodeId { get; set; }

    /// <summary>Gets or sets the activity type.</summary>
    public string ActivityTypeCode { get; set; } = PrjTimesheetVocabulary.DefaultActivity;

    /// <summary>Gets or sets the decision of the project manager.</summary>
    public string ApprovalStatus { get; set; } = PrjTimesheetVocabulary.Pending;

    /// <summary>Gets or sets who approved as project manager.</summary>
    public Guid? PmApprovedBy { get; set; }

    /// <summary>Gets or sets when the project manager approved.</summary>
    public DateTime? PmApprovedAt { get; set; }

    /// <summary>Gets or sets why the project manager rejected.</summary>
    public string? PmRejectionReason { get; set; }

    /// <summary>Gets or sets the billing state.</summary>
    public string BillingStatus { get; set; } = PrjTimesheetVocabulary.Unbilled;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
