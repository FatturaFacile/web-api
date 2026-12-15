// <copyright file="RouteStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaves.Routing;

/// <summary>One step of a route.</summary>
/// <param name="Key">The key of the stop.</param>
/// <param name="Sequence">The position in the walk, from 1.</param>
/// <param name="DistanceMeters">The walk from the previous stop.</param>
public sealed record RouteStep(int Key, int Sequence, double DistanceMeters);
