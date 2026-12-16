// <copyright file="BridgeFiguresDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Variance;

/// <summary>The figures one end of the margin bridge is built from.</summary>
/// <param name="Revenue">The revenue.</param>
/// <param name="Cogs">The direct material and labor.</param>
/// <param name="Overhead">The overheads and operating expenses.</param>
/// <param name="Quantity">The quantity sold.</param>
/// <param name="Margin">The margin.</param>
public sealed record BridgeFiguresDto(decimal Revenue, decimal Cogs, decimal Overhead, decimal Quantity, decimal Margin);
