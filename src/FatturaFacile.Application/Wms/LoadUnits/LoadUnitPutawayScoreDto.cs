// <copyright file="LoadUnitPutawayScoreDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// The parts of the score of a proposed bin.
/// </summary>
/// <param name="Velocity">Velocity class, up to 30.</param>
/// <param name="Capacity">Remaining capacity, up to 25.</param>
/// <param name="Consolidation">Same item already in the bin, up to 25.</param>
/// <param name="Distance">Closeness to the dock, up to 20.</param>
public sealed record LoadUnitPutawayScoreDto(double Velocity, double Capacity, double Consolidation, double Distance);
