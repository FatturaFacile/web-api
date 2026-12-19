// <copyright file="FrontierKpisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The key figures of the teleworking dashboard.</summary>
public sealed record FrontierKpisDto
{
    /// <summary>Gets the number of frontier workers.</summary>
    public int TotalFrontierWorkers { get; init; }

    /// <summary>Gets the number of workers of the old regime.</summary>
    public int OldRegime { get; init; }

    /// <summary>Gets the number of workers of the new regime.</summary>
    public int NewRegime { get; init; }

    /// <summary>Gets the number of workers in the warning zone or worse.</summary>
    public int WarningZone { get; init; }

    /// <summary>Gets the number of workers at risk or worse.</summary>
    public int AtRisk { get; init; }

    /// <summary>Gets the number of workers who breached the threshold.</summary>
    public int Breached { get; init; }
}
