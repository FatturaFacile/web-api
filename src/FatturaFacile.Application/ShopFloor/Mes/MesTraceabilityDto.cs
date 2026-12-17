// <copyright file="MesTraceabilityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>The traceability of a phase.</summary>
public sealed record MesTraceabilityDto
{
    /// <summary>Gets the phase.</summary>
    public MesPhaseDto Phase { get; init; } = new();

    /// <summary>Gets the time intervals.</summary>
    public IReadOnlyList<MesIntervalDto> Intervals { get; init; } = [];

    /// <summary>Gets the declarations.</summary>
    public IReadOnlyList<MesDeclarationDto> Declarations { get; init; } = [];

    /// <summary>Gets the scraps.</summary>
    public IReadOnlyList<MesScrapDto> Scraps { get; init; } = [];

    /// <summary>Gets the consumed lots.</summary>
    public IReadOnlyList<MesMaterialDto> Materials { get; init; } = [];
}
