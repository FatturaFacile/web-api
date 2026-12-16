// <copyright file="RolledOperation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Structure;

namespace FatturaFacile.Application.ManufacturingCosting.Rollup;

/// <summary>A routing operation of a rolled item.</summary>
/// <param name="Operation">The operation.</param>
/// <param name="RoutingId">The routing.</param>
/// <param name="Costs">The costs per unit of output.</param>
public sealed record RolledOperation(CostingOperation Operation, Guid RoutingId, CostFigures Costs);
