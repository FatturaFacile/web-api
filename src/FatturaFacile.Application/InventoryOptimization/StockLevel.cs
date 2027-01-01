// <copyright file="StockLevel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The stock level.</summary>
/// <param name="OnHand">The on hand.</param>
/// <param name="Reserved">The reserved.</param>
/// <param name="Since">The since.</param>
public sealed record StockLevel(double OnHand, double Reserved, DateTime? Since);
