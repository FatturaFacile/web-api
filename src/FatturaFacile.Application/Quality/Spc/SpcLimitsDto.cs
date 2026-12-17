// <copyright file="SpcLimitsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>The limits of the X-bar and range charts.</summary>
public sealed record SpcLimitsDto
{
    /// <summary>Gets the limits of the means.</summary>
    public SpcLimitSetDto Xbar { get; init; } = new();

    /// <summary>Gets the limits of the ranges.</summary>
    public SpcLimitSetDto Range { get; init; } = new();
}
