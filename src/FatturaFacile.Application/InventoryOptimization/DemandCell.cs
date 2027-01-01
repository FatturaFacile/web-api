// <copyright file="DemandCell.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The demand cell.</summary>
/// <param name="Quantity">The quantity.</param>
/// <param name="Value">The value.</param>
/// <param name="Picks">The picks.</param>
public sealed record DemandCell(double Quantity, double Value, int Picks);
