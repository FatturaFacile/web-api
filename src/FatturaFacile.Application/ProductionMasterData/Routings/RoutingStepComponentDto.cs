// <copyright file="RoutingStepComponentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>A bill of materials line consumed by an operation.</summary>
public sealed record RoutingStepComponentDto
{
    /// <summary>Gets the bill of materials line.</summary>
    public Guid BomComponentId { get; init; }

    /// <summary>Gets a value indicating whether the line is issued on completion.</summary>
    public bool BackflushOnCompletion { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
