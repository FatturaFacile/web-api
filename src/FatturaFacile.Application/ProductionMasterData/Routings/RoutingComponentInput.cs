// <copyright file="RoutingComponentInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>A bill of materials line linked to an operation.</summary>
public sealed record RoutingComponentInput
{
    /// <summary>Gets the bill of materials line.</summary>
    public Optional<Guid?> BomComponentId { get; init; }

    /// <summary>Gets whether the line is issued when the operation completes.</summary>
    public Optional<bool?> BackflushOnCompletion { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
