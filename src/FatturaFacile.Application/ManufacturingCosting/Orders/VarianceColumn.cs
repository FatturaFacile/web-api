// <copyright file="VarianceColumn.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>One variance column of a line.</summary>
/// <param name="Name">The name of the column.</param>
/// <param name="Get">Reads the column.</param>
/// <param name="Set">Writes the column.</param>
public sealed record VarianceColumn(string Name, Func<VarianceLine, decimal> Get, Action<VarianceLine, decimal> Set);
