// <copyright file="SubmitRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>
/// Submits a leave or permit request for an employee (a member submits for the own employee record, a manager for anybody): the
/// days and hours are resolved, the overlaps, the Legge 104 limit, the department staffing and the balance are checked, the amount is
/// reserved on the ledger and the approval chain of the leave type is started. A leave type whose policy needs no approval is approved at once.
/// </summary>
public sealed record SubmitRequestCommand : ICommand<LmRequestDto>, ITransactionalRequest
{
    /// <summary>Gets the employee.</summary>
    public Guid? EmployeeId { get; init; }

    /// <summary>Gets the policy to follow, or null for the active policy of the country and leave type.</summary>
    public Guid? PolicyId { get; init; }

    /// <summary>Gets the country, or null for the one of the employee.</summary>
    public string? Country { get; init; }

    /// <summary>Gets the leave type code.</summary>
    public string? LeaveType { get; init; }

    /// <summary>Gets the first day.</summary>
    public DateOnly? StartDate { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly? EndDate { get; init; }

    /// <summary>Gets the part of a day: morning, afternoon, half_day or hourly:N.</summary>
    public string? HalfDayOrHourlyDuration { get; init; }

    /// <summary>Gets the unit, or null for the one of the policy or leave type.</summary>
    public string? DurationUnit { get; init; }

    /// <summary>Gets the days requested, or null to count them.</summary>
    public decimal? RequestedDays { get; init; }

    /// <summary>Gets the hours requested, or null to derive them.</summary>
    public decimal? RequestedHours { get; init; }

    /// <summary>Gets the reference of the Legge 104 beneficiary.</summary>
    public string? Legge104BeneficiaryRef { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the free metadata as a JSON object.</summary>
    public string? MetadataJson { get; init; }
}
