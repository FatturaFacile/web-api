// <copyright file="CockpitOrdersDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>The production orders not closed.</summary>
/// <param name="ByStrategy">The released and running orders by MTO, MTS and ATO.</param>
/// <param name="ByStatus">The orders by status.</param>
/// <param name="Open">The released and running orders.</param>
public sealed record CockpitOrdersDto(IReadOnlyDictionary<string, int> ByStrategy, IReadOnlyDictionary<string, int> ByStatus, int Open);
