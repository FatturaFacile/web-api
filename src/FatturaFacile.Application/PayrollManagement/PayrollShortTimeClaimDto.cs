// <copyright file="PayrollShortTimeClaimDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A monthly short-time work claim, as returned to clients.</summary>
public sealed record PayrollShortTimeClaimDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company, none for a shared row.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the case.</summary>
    public Guid CaseId { get; init; }

    /// <summary>Gets the calendar year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the month (1-12).</summary>
    public int Month { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the hours of work lost by the employees who consented.</summary>
    public string TotalLostHours { get; init; } = "0.00";

    /// <summary>Gets the compensation of the claim.</summary>
    public string TotalCompensation { get; init; } = "0.00";

    /// <summary>Gets when the compensation was applied to the payroll.</summary>
    public DateTime? AppliedAt { get; init; }

    /// <summary>Gets when the claim was submitted to the authority.</summary>
    public DateTime? SubmittedAt { get; init; }

    /// <summary>Gets the compensation paid out by the authority.</summary>
    public string? ReimbursedAmount { get; init; }

    /// <summary>Gets the date the authority paid the compensation.</summary>
    public DateOnly? ReimbursedOn { get; init; }

    /// <summary>Gets the employees of the claim; empty in the lists of cases.</summary>
    public IReadOnlyList<PayrollShortTimeClaimLineDto> Lines { get; init; } = [];

    /// <summary>Gets the moment the row was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the moment the row was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets a value indicating whether the row is shared by every company.</summary>
    public bool IsGeneric { get; init; }
}
