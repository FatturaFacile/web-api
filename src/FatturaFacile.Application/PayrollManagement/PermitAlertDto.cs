// <copyright file="PermitAlertDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A Swiss residence or work permit that has expired or is about to expire.</summary>
public sealed record PermitAlertDto
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name of the employee.</summary>
    public string EmployeeName { get; init; } = string.Empty;

    /// <summary>Gets the type of the permit.</summary>
    public string? PermitType { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly ValidUntil { get; init; }

    /// <summary>Gets the days left, negative when the permit has expired.</summary>
    public int DaysRemaining { get; init; }

    /// <summary>Gets the state: "expired" or "expiring".</summary>
    public string Status { get; init; } = PermitAlertStatuses.Expiring;
}
