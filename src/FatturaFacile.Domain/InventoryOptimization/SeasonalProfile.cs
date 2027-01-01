// <copyright file="SeasonalProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The seasonal profile.</summary>
/// <param name="IsDefault">The is default.</param>
/// <param name="Months">The months.</param>
public sealed record SeasonalProfile(bool IsDefault, IReadOnlyList<SeasonalMonth> Months);
