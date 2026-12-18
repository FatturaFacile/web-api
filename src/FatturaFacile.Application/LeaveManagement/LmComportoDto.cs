// <copyright file="LmComportoDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>The Italian comporto of an employee.</summary>
public sealed record LmComportoDto
{
    /// <summary>Gets a value indicating whether the rule applies to the country.</summary>
    public bool Applicable { get; init; }

    /// <summary>Gets the months of the window.</summary>
    public int WindowMonths { get; init; }

    /// <summary>Gets the sick days allowed in the window.</summary>
    public int MaxDays { get; init; }

    /// <summary>Gets the sick days in the window.</summary>
    public decimal SickDaysInWindow { get; init; }

    /// <summary>Gets the sick days left.</summary>
    public decimal RemainingDays { get; init; }

    /// <summary>Gets the share of the allowance used.</summary>
    public decimal UtilizationPercent { get; init; }

    /// <summary>Gets the status: ok, warning_75, critical_90 or exceeded.</summary>
    public string Status { get; init; } = string.Empty;
}
