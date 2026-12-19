// <copyright file="LmRequestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>A leave request as returned to clients.</summary>
public sealed record LmRequestDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the request number.</summary>
    public string RequestNumber { get; init; } = string.Empty;

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name of the employee.</summary>
    public string? EmployeeName { get; init; }

    /// <summary>Gets the number of the employee.</summary>
    public string? EmployeeNumber { get; init; }

    /// <summary>Gets the department.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the name of the department.</summary>
    public string? DepartmentName { get; init; }

    /// <summary>Gets the policy.</summary>
    public Guid? PolicyId { get; init; }

    /// <summary>Gets the ledger.</summary>
    public Guid? LedgerId { get; init; }

    /// <summary>Gets the country.</summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>Gets the leave type code.</summary>
    public string LeaveType { get; init; } = string.Empty;

    /// <summary>Gets the first day (yyyy-MM-dd).</summary>
    public string StartDate { get; init; } = string.Empty;

    /// <summary>Gets the last day (yyyy-MM-dd).</summary>
    public string EndDate { get; init; } = string.Empty;

    /// <summary>Gets the part of a day.</summary>
    public string? HalfDayOrHourlyDuration { get; init; }

    /// <summary>Gets the unit.</summary>
    public string DurationUnit { get; init; } = string.Empty;

    /// <summary>Gets the days requested.</summary>
    public decimal RequestedDays { get; init; }

    /// <summary>Gets the hours requested.</summary>
    public decimal RequestedHours { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the INPS protocol (PUC).</summary>
    public string? InpsMedicalCertificateProtocolNumber { get; init; }

    /// <summary>Gets the SUVA claim number.</summary>
    public string? SuvaClaimNumber { get; init; }

    /// <summary>Gets the INAIL claim number.</summary>
    public string? InailClaimNumber { get; init; }

    /// <summary>Gets the document of the medical certificate.</summary>
    public Guid? MedicalCertificateDocId { get; init; }

    /// <summary>Gets the day the certificate was issued.</summary>
    public string? CertificateIssueDate { get; init; }

    /// <summary>Gets a value indicating whether the accident is occupational.</summary>
    public bool? IsAccidentOccupational { get; init; }

    /// <summary>Gets a value indicating whether the absence is the fault of the employee.</summary>
    public bool IsFaultAbsence { get; init; }

    /// <summary>Gets a value indicating whether the absence relates to a pregnancy.</summary>
    public bool IsPregnancyRelated { get; init; }

    /// <summary>Gets the waiting days of the IJM/KTG insurance.</summary>
    public int? IjmKtgWaitingDays { get; init; }

    /// <summary>Gets the IPG/EO allowance code.</summary>
    public string? IpgEoAllowanceCode { get; init; }

    /// <summary>Gets the reference of the Legge 104 beneficiary.</summary>
    [JsonPropertyName("legge_104_beneficiary_ref")]
    public string? Legge104BeneficiaryRef { get; init; }

    /// <summary>Gets the indemnity breakdown.</summary>
    public LmIndemnityDto? IndemnityBreakdown { get; init; }

    /// <summary>Gets the staffing check.</summary>
    public LmStaffingCheckDto? StaffingCheckResult { get; init; }

    /// <summary>Gets the workflow instance.</summary>
    public Guid? WorkflowInstanceId { get; init; }

    /// <summary>Gets a value indicating whether a workflow decides the request.</summary>
    public bool IsLocked { get; init; }

    /// <summary>Gets when the request was approved.</summary>
    public DateTime? ApprovedAt { get; init; }

    /// <summary>Gets the reason of a rejection or cancellation.</summary>
    public string? RejectionReason { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the approval steps.</summary>
    public IReadOnlyList<LmApprovalStepDto> ApprovalSteps { get; init; } = [];
}
