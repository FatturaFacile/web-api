// <copyright file="FrontierThresholdsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The teleworking thresholds in force, in percent.</summary>
public sealed record FrontierThresholdsDto
{
    /// <summary>Gets the ratio from which a worker is in the warning zone.</summary>
    public double Warning { get; init; }

    /// <summary>Gets the ratio from which a worker is at risk.</summary>
    public double Critical { get; init; }

    /// <summary>Gets the ratio from which the frontier status is lost.</summary>
    public double Breach { get; init; }
}
