// <copyright file="EbaDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>The EBA aligned sections.</summary>
public sealed record EbaDto
{
    /// <summary>Gets the sections.</summary>
    public IReadOnlyList<ReportSectionDto> Sections { get; init; } = [];
}
