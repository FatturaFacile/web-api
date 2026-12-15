// <copyright file="RoutePoint.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaves.Routing;

/// <summary>The floor position of a stop.</summary>
/// <param name="Key">The key of the stop.</param>
/// <param name="X">Across the aisles, in meters.</param>
/// <param name="Y">Along the aisle, in meters.</param>
/// <param name="Z">The height, in meters.</param>
/// <param name="Aisle">The aisle the stop is in; empty for the depot.</param>
/// <param name="BinCode">The bin code.</param>
public sealed record RoutePoint(int Key, double X, double Y, double Z, string Aisle, string BinCode);
