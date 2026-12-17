// <copyright file="NcrCopqDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>The cost of poor quality of an NCR.</summary>
/// <param name="ScrapCost">The scrap cost.</param>
/// <param name="ReworkLaborCost">The rework labour cost.</param>
/// <param name="ReworkMaterialCost">The rework material cost.</param>
/// <param name="AdminCost">The administrative cost.</param>
/// <param name="ReturnCost">The return cost.</param>
/// <param name="Total">The total.</param>
public sealed record NcrCopqDto(decimal ScrapCost, decimal ReworkLaborCost, decimal ReworkMaterialCost, decimal AdminCost, decimal ReturnCost, decimal Total);
