// <copyright file="ListInspectionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>The inspections.</summary>
public sealed record ListInspectionsQuery : IQuery<GridResult<ProductionInspectionDto>>
{
    /// <summary>Gets the grid.</summary>
    public required GridRequest Grid { get; init; }

    /// <summary>Gets the production order filter.</summary>
    public string? ProductionOrderId { get; init; }

    /// <summary>Gets the point filter.</summary>
    public string? InspectionPoint { get; init; }

    /// <summary>Gets the status filter.</summary>
    public string? Status { get; init; }
}
