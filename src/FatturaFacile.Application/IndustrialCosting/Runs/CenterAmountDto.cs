// <copyright file="CenterAmountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>An amount of a cost center.</summary>
/// <param name="CostCenter">The center code.</param>
/// <param name="Amount">The amount.</param>
public sealed record CenterAmountDto(string CostCenter, decimal Amount);
