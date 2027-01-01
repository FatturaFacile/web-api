// <copyright file="WindowAnalysis.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The window analysis.</summary>
/// <param name="Quantity">The quantity.</param>
/// <param name="Picks">The picks.</param>
/// <param name="Daily">The daily.</param>
/// <param name="Monthly">The monthly.</param>
/// <param name="Days">The days.</param>
/// <param name="From">The from.</param>
/// <param name="To">The to.</param>
public sealed record WindowAnalysis(
    double Quantity,
    int Picks,
    DemandProfile Daily,
    DemandProfile Monthly,
    IReadOnlyDictionary<DateOnly, double> Days,
    DateOnly From,
    DateOnly To);
