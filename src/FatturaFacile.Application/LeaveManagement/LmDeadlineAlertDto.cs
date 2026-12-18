// <copyright file="LmDeadlineAlertDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>A vacation balance about to expire.</summary>
public sealed record LmDeadlineAlertDto
{
    /// <summary>Gets the leave type code.</summary>
    public string LeaveType { get; init; } = string.Empty;

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the deadline, yyyy-MM-dd.</summary>
    public string DeadlineDate { get; init; } = string.Empty;

    /// <summary>Gets the amount that expires.</summary>
    public decimal ExpiringAmount { get; init; }

    /// <summary>Gets the alert level.</summary>
    public string? AlertLevel { get; init; }
}
