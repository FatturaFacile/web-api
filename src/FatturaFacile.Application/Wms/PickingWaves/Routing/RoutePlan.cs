// <copyright file="RoutePlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaves.Routing;

/// <summary>The stops in walking order and the length of the tour from the depot and back.</summary>
/// <param name="Steps">The steps.</param>
/// <param name="TotalMeters">The length of the tour.</param>
public sealed record RoutePlan(IReadOnlyList<RouteStep> Steps, double TotalMeters);
