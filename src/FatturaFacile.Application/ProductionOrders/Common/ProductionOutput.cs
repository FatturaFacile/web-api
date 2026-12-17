// <copyright file="ProductionOutput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionOrders.Common;

/// <summary>The output to receive.</summary>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitCost">The unit cost.</param>
/// <param name="Date">The posting date.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="SerialNumbers">The serial numbers.</param>
public sealed record ProductionOutput(decimal Quantity, decimal UnitCost, DateOnly Date, string? LotNumber, IReadOnlyList<string> SerialNumbers);
