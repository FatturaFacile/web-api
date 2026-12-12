// <copyright file="LoadUnitDimensions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The weight and size limits of a load unit.
/// </summary>
/// <param name="TareWeightKg">The weight of the empty container.</param>
/// <param name="MaxWeightKg">The most the loaded unit may weigh.</param>
/// <param name="LengthCm">The length.</param>
/// <param name="WidthCm">The width.</param>
/// <param name="HeightCm">The height.</param>
public sealed record LoadUnitDimensions(decimal TareWeightKg, decimal? MaxWeightKg, decimal? LengthCm, decimal? WidthCm, decimal? HeightCm);
