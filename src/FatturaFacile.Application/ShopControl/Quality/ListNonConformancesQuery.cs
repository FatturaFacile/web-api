// <copyright file="ListNonConformancesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>The non-conformances.</summary>
public sealed record ListNonConformancesQuery : IQuery<GridResult<ProductionNonConformanceDto>>
{
    /// <summary>Gets the grid.</summary>
    public required GridRequest Grid { get; init; }

    /// <summary>Gets the status filter.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the severity filter.</summary>
    public string? Severity { get; init; }
}
