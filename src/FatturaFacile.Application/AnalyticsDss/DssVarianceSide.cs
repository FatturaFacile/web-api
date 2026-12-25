// <copyright file="DssVarianceSide.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>One side of a variance: volume, unit price, unit cost and fixed expense.</summary>
/// <param name="Units">The units.</param>
/// <param name="UnitPrice">The revenue per unit.</param>
/// <param name="UnitCost">The cost of goods per unit.</param>
/// <param name="Opex">The operating expense.</param>
public sealed record DssVarianceSide(decimal Units, decimal UnitPrice, decimal UnitCost, decimal Opex);
