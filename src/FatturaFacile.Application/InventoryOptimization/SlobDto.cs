// <copyright file="SlobDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The slob dto.</summary>
/// <param name="TotalValue">The total value.</param>
/// <param name="SharePct">The share pct.</param>
/// <param name="DeadStockZValue">The dead stock z value.</param>
/// <param name="Buckets">The buckets.</param>
public sealed record SlobDto(decimal TotalValue, decimal SharePct, decimal DeadStockZValue, IReadOnlyList<SlobBucketDto> Buckets);
