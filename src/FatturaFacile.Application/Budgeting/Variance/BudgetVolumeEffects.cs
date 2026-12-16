// <copyright file="BudgetVolumeEffects.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>The volume and price effects of one cell.</summary>
/// <param name="Volume">(actual quantity - budget quantity) x budget price.</param>
/// <param name="Price">The rest of the variance.</param>
/// <param name="BudgetPrice">The budget price.</param>
/// <param name="ActualPrice">The actual price; null when the actual quantity is zero.</param>
public sealed record BudgetVolumeEffects(decimal Volume, decimal Price, decimal BudgetPrice, decimal? ActualPrice);
