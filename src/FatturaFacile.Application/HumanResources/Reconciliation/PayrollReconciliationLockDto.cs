// <copyright file="PayrollReconciliationLockDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>The snapshot stored when a payroll month is locked.</summary>
public sealed record PayrollReconciliationLockDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the month.</summary>
    public int Month { get; init; }

    /// <summary>Gets the status: active or superseded.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the monthly closing the lock made.</summary>
    public Guid? TimePeriodClosingId { get; init; }

    /// <summary>Gets the instant of the lock.</summary>
    public DateTime? LockedAt { get; init; }

    /// <summary>Gets who locked the month.</summary>
    public Guid? LockedBy { get; init; }

    /// <summary>Gets the blocking anomalies at lock time.</summary>
    public int BlockingAnomalies { get; init; }

    /// <summary>Gets the warnings at lock time.</summary>
    public int WarningAnomalies { get; init; }

    /// <summary>Gets a value indicating whether blocking anomalies were overridden.</summary>
    public bool Overridden { get; init; }

    /// <summary>Gets the reason that overrode the blocking anomalies.</summary>
    public string? OverrideReason { get; init; }

    /// <summary>Gets the payable hours of the whole company.</summary>
    public PayableHoursDto Totals { get; init; } = new();

    /// <summary>Gets how many employees the snapshot holds.</summary>
    public int Employees { get; init; }
}
