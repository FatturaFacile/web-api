// <copyright file="RegisterSickInpsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>
/// Registers a sick leave (with the nine character INPS protocol of the telematic certificate, or the IJM/KTG Wartefrist), an accident
/// (SUVA or INAIL claim) or an IPG/EO service absence, and computes the statutory indemnity. The registration is approved at once unless
/// "auto_approve" is false; it moves no balance.
/// </summary>
public sealed record RegisterSickInpsCommand : ICommand<LmRequestDto>, ITransactionalRequest
{
    /// <summary>Gets the employee.</summary>
    public Guid? EmployeeId { get; init; }

    /// <summary>Gets the policy to follow, or null for the active policy of the country and leave type.</summary>
    public Guid? PolicyId { get; init; }

    /// <summary>Gets the country, or null for the one of the employee.</summary>
    public string? Country { get; init; }

    /// <summary>Gets the leave type code, or null for sick leave.</summary>
    public string? LeaveType { get; init; }

    /// <summary>Gets the first day.</summary>
    public DateOnly? StartDate { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly? EndDate { get; init; }

    /// <summary>Gets the part of a day.</summary>
    public string? HalfDayOrHourlyDuration { get; init; }

    /// <summary>Gets the days requested, or null to count them.</summary>
    public decimal? RequestedDays { get; init; }

    /// <summary>Gets the hours requested, or null to derive them.</summary>
    public decimal? RequestedHours { get; init; }

    /// <summary>Gets the INPS protocol (PUC) of the certificate.</summary>
    public string? InpsMedicalCertificateProtocolNumber { get; init; }

    /// <summary>Gets the SUVA claim number.</summary>
    public string? SuvaClaimNumber { get; init; }

    /// <summary>Gets the INAIL claim number.</summary>
    public string? InailClaimNumber { get; init; }

    /// <summary>Gets the document of the medical certificate.</summary>
    public Guid? MedicalCertificateDocId { get; init; }

    /// <summary>Gets the day the certificate was issued.</summary>
    public DateOnly? CertificateIssueDate { get; init; }

    /// <summary>Gets a value indicating whether the accident is occupational.</summary>
    public bool? IsAccidentOccupational { get; init; }

    /// <summary>Gets a value indicating whether the absence is the fault of the employee.</summary>
    public bool? IsFaultAbsence { get; init; }

    /// <summary>Gets a value indicating whether the absence relates to a pregnancy.</summary>
    public bool? IsPregnancyRelated { get; init; }

    /// <summary>Gets the waiting days of the IJM/KTG insurance.</summary>
    public int? IjmKtgWaitingDays { get; init; }

    /// <summary>Gets the IPG/EO allowance code.</summary>
    public string? IpgEoAllowanceCode { get; init; }

    /// <summary>Gets a value indicating whether the registration is approved at once; true when not sent.</summary>
    public bool? AutoApprove { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
