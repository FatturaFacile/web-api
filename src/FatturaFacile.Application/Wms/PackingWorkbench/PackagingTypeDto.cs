// <copyright file="PackagingTypeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// A packaging type offered at the workbench.
/// </summary>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="TareKg">The weight of the empty packaging.</param>
/// <param name="LengthCm">The outer length.</param>
/// <param name="WidthCm">The outer width.</param>
/// <param name="HeightCm">The outer height.</param>
/// <param name="MaxWeightKg">The heaviest gross weight.</param>
/// <param name="Source">"master" or "default".</param>
public sealed record PackagingTypeDto(
    string Code,
    string Name,
    decimal TareKg,
    decimal LengthCm,
    decimal WidthCm,
    decimal HeightCm,
    decimal? MaxWeightKg,
    string Source);
