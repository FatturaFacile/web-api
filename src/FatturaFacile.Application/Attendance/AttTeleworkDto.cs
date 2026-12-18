// <copyright file="AttTeleworkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The telework quota of the year of a cross-border commuter.</summary>
public sealed record AttTeleworkDto
{
    /// <summary>Gets or initializes a value indicating whether the employee is a cross-border commuter.</summary>
    public bool Applicable { get; init; }

    /// <summary>Gets the remote days.</summary>
    public int TeleworkDays { get; init; }

    /// <summary>Gets the days with worked time.</summary>
    public int WorkingDays { get; init; }

    /// <summary>Gets the share of remote days.</summary>
    public double Percentage { get; init; }

    /// <summary>Gets the quota.</summary>
    public double MaximumPercentage { get; init; }

    /// <summary>Gets the share from which the warning shows.</summary>
    public double WarningPercentage { get; init; }

    /// <summary>Gets the year.</summary>
    public int Year { get; init; }
}
