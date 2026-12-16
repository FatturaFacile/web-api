// <copyright file="FinancialKpisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Kpis;

/// <summary>The working capital ratios with their monthly history.</summary>
public sealed record FinancialKpisDto
{
    /// <summary>Gets the date of the current snapshot.</summary>
    public DateOnly? AsOf { get; init; }

    /// <summary>Gets the latest ratios.</summary>
    public KpiPointDto? Current { get; init; }

    /// <summary>Gets the ratios before the latest.</summary>
    public KpiPointDto? Previous { get; init; }

    /// <summary>Gets the changes of the ratios.</summary>
    public KpiDeltasDto? Deltas { get; init; }

    /// <summary>Gets the countback days sales outstanding.</summary>
    public decimal? CountbackDso { get; init; }

    /// <summary>Gets the history, oldest first.</summary>
    public IReadOnlyList<KpiPointDto> History { get; init; } = [];

    /// <summary>Gets the explanation of every ratio.</summary>
    public IReadOnlyDictionary<string, string> Formulas { get; init; } = FinancialKpiCalculator.Formulas;
}
