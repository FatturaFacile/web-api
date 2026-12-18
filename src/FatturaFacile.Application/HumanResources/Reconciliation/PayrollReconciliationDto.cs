// <copyright file="PayrollReconciliationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>The reconciliation of a month: summary, payable hours per employee and in total, and one page of anomalies.</summary>
public sealed record PayrollReconciliationDto
{
    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the month.</summary>
    public int Month { get; init; }

    /// <summary>Gets the first day, as yyyy-MM-dd.</summary>
    public string From { get; init; } = string.Empty;

    /// <summary>Gets the last day, as yyyy-MM-dd.</summary>
    public string To { get; init; } = string.Empty;

    /// <summary>Gets the state of the monthly closing: open, closed or reopened.</summary>
    public string ClosingStatus { get; init; } = string.Empty;

    /// <summary>Gets the monthly closing, when there is one.</summary>
    public Guid? ClosingId { get; init; }

    /// <summary>Gets the headline figures.</summary>
    public ReconciliationSummaryDto Summary { get; init; } = new(0, 0, 0, CanLock: true, Locked: false);

    /// <summary>Gets the payable hours of the whole company.</summary>
    public PayableHoursDto Totals { get; init; } = new();

    /// <summary>Gets the employees.</summary>
    public IReadOnlyList<ReconciliationEmployeeDto> Employees { get; init; } = [];

    /// <summary>Gets the page of anomalies.</summary>
    public IReadOnlyList<ReconciliationAnomalyDto> Anomalies { get; init; } = [];
}
