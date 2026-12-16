// <copyright file="PfnIndicatorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>The net financial position and its ratio to the EBITDA.</summary>
public sealed record PfnIndicatorDto
{
    /// <summary>Gets the financial debt.</summary>
    public string FinancialDebt { get; init; } = string.Empty;

    /// <summary>Gets the cash.</summary>
    public string Cash { get; init; } = string.Empty;

    /// <summary>Gets the net financial position.</summary>
    public string Pfn { get; init; } = string.Empty;

    /// <summary>Gets the EBITDA.</summary>
    public string Ebitda { get; init; } = string.Empty;

    /// <summary>Gets the ratio.</summary>
    public string? PfnEbitda { get; init; }

    /// <summary>Gets the maximum ratio.</summary>
    public string MaxRatio { get; init; } = string.Empty;

    /// <summary>Gets not_applicable, ok, watch or breach.</summary>
    public string Status { get; init; } = string.Empty;
}
