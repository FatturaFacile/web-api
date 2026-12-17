// <copyright file="ListQualityPlansQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>The inspection plans.</summary>
public sealed record ListQualityPlansQuery : IQuery<GridResult<ProductionQualityPlanDto>>
{
    /// <summary>Gets the grid.</summary>
    public required GridRequest Grid { get; init; }
}
