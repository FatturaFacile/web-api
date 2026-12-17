// <copyright file="RoutingCostDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Routings.Calculation;

/// <summary>The standard cost of one step.</summary>
/// <param name="Setup">The setup cost.</param>
/// <param name="MachineRun">The machine run cost.</param>
/// <param name="DirectLabor">The direct labor cost.</param>
/// <param name="Overhead">The overhead.</param>
/// <param name="Subcontracting">The subcontracting cost.</param>
/// <param name="Material">The material cost.</param>
/// <param name="Total">The total.</param>
public sealed record RoutingCostDto(decimal Setup, decimal MachineRun, decimal DirectLabor, decimal Overhead, decimal Subcontracting, decimal Material, decimal Total);
