// <copyright file="SensitivityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Sensitivity;

/// <summary>The margin sensitivity to a shock of foreign currencies against the reporting currency; a simulation, nothing is saved.</summary>
public sealed record SensitivityDto
{
    /// <summary>Gets the day the simulation is computed for.</summary>
    public DateOnly AsOf { get; init; }

    /// <summary>Gets the reporting currency.</summary>
    public string ReportingCurrency { get; init; } = string.Empty;

    /// <summary>Gets the shocks in percent per currency.</summary>
    public IReadOnlyDictionary<string, decimal> Shocks { get; init; } = new Dictionary<string, decimal>(StringComparer.Ordinal);

    /// <summary>Gets the shocks the screens offer as presets, in percent.</summary>
    public IReadOnlyList<decimal> Presets { get; init; } = [];

    /// <summary>Gets the effect per currency.</summary>
    public IReadOnlyDictionary<string, SensitivityCurrencyDto> Currencies { get; init; } = new Dictionary<string, SensitivityCurrencyDto>(StringComparer.Ordinal);

    /// <summary>Gets the totals.</summary>
    public required SensitivityTotalsDto Totals { get; init; }
}
