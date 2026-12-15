// <copyright file="RouteStop.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaves.Routing;

/// <summary>A bin to visit. Measured coordinates (meters) win over the grid derived from the aisle and the walk sequence.</summary>
/// <param name="Key">The key of the stop in the route.</param>
/// <param name="Zone">The zone code.</param>
/// <param name="Aisle">The aisle code.</param>
/// <param name="WalkSequence">The position along the aisle, if known.</param>
/// <param name="X">The measured X.</param>
/// <param name="Y">The measured Y.</param>
/// <param name="Z">The measured height.</param>
/// <param name="BinCode">The bin code.</param>
public sealed record RouteStop(int Key, string Zone, string Aisle, int? WalkSequence, double? X, double? Y, double? Z, string BinCode);
