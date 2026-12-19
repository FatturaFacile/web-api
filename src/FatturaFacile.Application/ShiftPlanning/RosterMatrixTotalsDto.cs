// <copyright file="RosterMatrixTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>The totals of a roster matrix.</summary>
public sealed record RosterMatrixTotalsDto
{
    /// <summary>Gets the estimated labour cost.</summary>
    public decimal LaborCost { get; init; }

    /// <summary>Gets the estimated labour cost per local day.</summary>
    public IReadOnlyDictionary<string, decimal> LaborCostByDay { get; init; } = new Dictionary<string, decimal>(StringComparer.Ordinal);

    /// <summary>Gets the worked minutes of the assigned shifts.</summary>
    public int ScheduledMinutes { get; init; }

    /// <summary>Gets the number of open shifts.</summary>
    public int OpenShifts { get; init; }

    /// <summary>Gets the number of blocking findings.</summary>
    public int BlockingIssues { get; init; }

    /// <summary>Gets the number of warnings.</summary>
    public int Warnings { get; init; }
}
