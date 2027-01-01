// <copyright file="SlobBucketDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The slob bucket dto.</summary>
/// <param name="Key">The key.</param>
/// <param name="MinDays">The min days.</param>
/// <param name="Value">The value.</param>
/// <param name="ItemCount">The item count.</param>
public sealed record SlobBucketDto(string Key, int MinDays, decimal Value, int ItemCount);
