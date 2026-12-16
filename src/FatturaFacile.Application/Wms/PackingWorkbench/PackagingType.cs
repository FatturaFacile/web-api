// <copyright file="PackagingType.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// A packaging a packer can choose: a carton type of the company, or an entry of the default catalogue.
/// </summary>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="LengthCm">The outer length.</param>
/// <param name="WidthCm">The outer width.</param>
/// <param name="HeightCm">The outer height.</param>
/// <param name="TareKg">The weight of the empty packaging.</param>
/// <param name="MaxWeightKg">The heaviest gross weight, or null for no limit.</param>
/// <param name="UnitCost">The cost of one, used to prefer the cheaper of two equal sizes.</param>
/// <param name="Source">"master" for a carton type of the company, "default" for the catalogue.</param>
/// <param name="Cartonizable">Whether the automatic proposal may choose it (a pallet is not).</param>
public sealed record PackagingType(
    string Code,
    string Name,
    decimal LengthCm,
    decimal WidthCm,
    decimal HeightCm,
    decimal TareKg,
    decimal? MaxWeightKg,
    decimal? UnitCost,
    string Source,
    bool Cartonizable);
