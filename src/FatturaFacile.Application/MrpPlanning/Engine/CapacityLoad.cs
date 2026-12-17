// <copyright file="CapacityLoad.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MrpPlanning.Engine;

/// <summary>The load of a work center on a day.</summary>
/// <param name="WorkCenterId">The work center.</param>
/// <param name="Date">The day.</param>
/// <param name="AvailableMinutes">The available minutes.</param>
/// <param name="LoadedMinutes">The loaded minutes.</param>
public sealed record CapacityLoad(
    Guid WorkCenterId,
    DateOnly Date,
    int AvailableMinutes,
    int LoadedMinutes);
