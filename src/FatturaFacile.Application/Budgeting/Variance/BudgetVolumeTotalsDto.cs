// <copyright file="BudgetVolumeTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>The totals of the volume and price analysis.</summary>
/// <param name="Budget">The budget.</param>
/// <param name="Actual">The actual.</param>
/// <param name="Variance">Actual minus budget.</param>
/// <param name="VolumeVariance">The volume effect.</param>
/// <param name="PriceVariance">The price effect.</param>
/// <param name="UndecomposedVariance">The variance that could not be split.</param>
public sealed record BudgetVolumeTotalsDto(string Budget, string Actual, string Variance, string VolumeVariance, string PriceVariance, string UndecomposedVariance);
