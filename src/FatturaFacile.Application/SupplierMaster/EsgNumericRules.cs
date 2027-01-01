// <copyright file="EsgNumericRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The range a numeric answer is scored on.</summary>
/// <param name="Min">The lowest value.</param>
/// <param name="Max">The highest value.</param>
/// <param name="HigherIsBetter">Whether a higher value scores more.</param>
public sealed record EsgNumericRules(decimal Min, decimal Max, bool HigherIsBetter);
