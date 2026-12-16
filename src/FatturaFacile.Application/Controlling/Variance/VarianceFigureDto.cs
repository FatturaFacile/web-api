// <copyright file="VarianceFigureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Variance;

/// <summary>Revenue, cost and margin.</summary>
/// <param name="Revenue">The revenue.</param>
/// <param name="Cost">The cost.</param>
/// <param name="Margin">The margin.</param>
public sealed record VarianceFigureDto(decimal Revenue, decimal Cost, decimal Margin);
