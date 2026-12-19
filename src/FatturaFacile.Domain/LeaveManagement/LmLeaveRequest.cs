// <copyright file="LmLeaveRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.LeaveManagement;

/// <summary>
/// A leave, sick, accident or permit request of leave management, with the statutory indemnity breakdown and the staffing check
/// of the day it was submitted. The Laravel table "lm_leave_requests" (the leave requests of human resources stay in
/// "hr_leave_requests"). The health identifiers and the notes are stored protected.
/// </summary>
public sealed class LmLeaveRequest : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the department of the employee when the request was submitted.</summary>
    public Guid? DepartmentId { get; set; }

    /// <summary>Gets or sets the entitlement policy the request follows.</summary>
    public Guid? PolicyId { get; set; }

    /// <summary>Gets or sets the ledger the request draws from.</summary>
    public Guid? LedgerId { get; set; }

    /// <summary>Gets or sets the request number.</summary>
    public string RequestNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the country whose rules apply.</summary>
    public string Country { get; set; } = LmCountries.Switzerland;

    /// <summary>Gets or sets the leave type code.</summary>
    public string LeaveType { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly StartDate { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly EndDate { get; set; }

    /// <summary>Gets or sets the part of a day: morning, afternoon, half_day or hourly:N.</summary>
    public string? HalfDayOrHourlyDuration { get; set; }

    /// <summary>Gets or sets the unit of the request.</summary>
    public string DurationUnit { get; set; } = LmUnitModes.Days;

    /// <summary>Gets or sets the days requested.</summary>
    public decimal RequestedDays { get; set; }

    /// <summary>Gets or sets the hours requested.</summary>
    public decimal RequestedHours { get; set; }

    /// <summary>Gets or sets the status, see <see cref="LmRequestStatuses"/>.</summary>
    public string Status { get; set; } = LmRequestStatuses.Draft;

    /// <summary>Gets or sets the INPS protocol (PUC) of the medical certificate, protected.</summary>
    public string? InpsMedicalCertificateProtocolNumber { get; set; }

    /// <summary>Gets or sets the SUVA claim number, protected.</summary>
    public string? SuvaClaimNumber { get; set; }

    /// <summary>Gets or sets the INAIL claim number, protected.</summary>
    public string? InailClaimNumber { get; set; }

    /// <summary>Gets or sets the document of the medical certificate.</summary>
    public Guid? MedicalCertificateDocId { get; set; }

    /// <summary>Gets or sets the day the certificate was issued.</summary>
    public DateOnly? CertificateIssueDate { get; set; }

    /// <summary>Gets or sets a value indicating whether the accident is occupational.</summary>
    public bool? IsAccidentOccupational { get; set; }

    /// <summary>Gets or sets a value indicating whether the absence is the fault of the employee.</summary>
    public bool IsFaultAbsence { get; set; }

    /// <summary>Gets or sets a value indicating whether the absence relates to a pregnancy.</summary>
    public bool IsPregnancyRelated { get; set; }

    /// <summary>Gets or sets the waiting days of the IJM/KTG insurance.</summary>
    public int? IjmKtgWaitingDays { get; set; }

    /// <summary>Gets or sets the IPG/EO allowance code.</summary>
    public string? IpgEoAllowanceCode { get; set; }

    /// <summary>Gets or sets the reference of the Legge 104 beneficiary, protected.</summary>
    public string? Legge104BeneficiaryRef { get; set; }

    /// <summary>Gets or sets the indemnity breakdown as JSON.</summary>
    public string? IndemnityBreakdownJson { get; set; }

    /// <summary>Gets or sets the staffing check as JSON.</summary>
    public string? StaffingCheckResultJson { get; set; }

    /// <summary>Gets or sets the workflow instance that decides the request.</summary>
    public Guid? WorkflowInstanceId { get; set; }

    /// <summary>Gets or sets a value indicating whether a workflow decides the request.</summary>
    public bool IsLocked { get; set; }

    /// <summary>Gets or sets the user who approved the request.</summary>
    public Guid? ApprovedByUserId { get; set; }

    /// <summary>Gets or sets when the request was approved.</summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>Gets or sets the reason of a rejection or cancellation, protected.</summary>
    public string? RejectionReason { get; set; }

    /// <summary>Gets or sets the notes, protected.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the free metadata as a JSON object.</summary>
    public string? MetadataJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
