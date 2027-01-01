// <copyright file="DemandProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The demand profile.</summary>
/// <param name="Mean">The mean.</param>
/// <param name="StdDev">The std dev.</param>
/// <param name="CoefficientOfVariation">The coefficient of variation.</param>
/// <param name="ZeroRatio">The zero ratio.</param>
/// <param name="Periods">The periods.</param>
/// <param name="NonZeroPeriods">The non zero periods.</param>
public sealed record DemandProfile(double Mean, double StdDev, double CoefficientOfVariation, double ZeroRatio, int Periods, int NonZeroPeriods);
