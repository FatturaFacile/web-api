// <copyright file="NcrCostFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>The cost components a request may send.</summary>
public abstract record NcrCostFields
{
    /// <summary>Gets the scrap cost.</summary>
    public Optional<decimal?> ScrapCost { get; init; }

    /// <summary>Gets the rework labour cost.</summary>
    public Optional<decimal?> ReworkLaborCost { get; init; }

    /// <summary>Gets the rework material cost.</summary>
    public Optional<decimal?> ReworkMaterialCost { get; init; }

    /// <summary>Gets the administrative cost.</summary>
    public Optional<decimal?> AdminCost { get; init; }

    /// <summary>Gets the return cost.</summary>
    public Optional<decimal?> ReturnCost { get; init; }
}
