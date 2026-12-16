// <copyright file="DebtServiceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>The debt service of the horizon.</summary>
public sealed record DebtServiceDto
{
    /// <summary>Gets the principal.</summary>
    public string Principal { get; init; } = string.Empty;

    /// <summary>Gets the interest.</summary>
    public string Interest { get; init; } = string.Empty;

    /// <summary>Gets the total.</summary>
    public string Total { get; init; } = string.Empty;
}
