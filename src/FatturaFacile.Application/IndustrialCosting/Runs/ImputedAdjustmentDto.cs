// <copyright file="ImputedAdjustmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>The imputed costs of a center.</summary>
/// <param name="CostCenter">The center code.</param>
/// <param name="DepreciationDelta">The depreciation delta.</param>
/// <param name="ImputedInterest">The interest.</param>
/// <param name="Total">The total.</param>
public sealed record ImputedAdjustmentDto(string CostCenter, decimal DepreciationDelta, decimal ImputedInterest, decimal Total);
