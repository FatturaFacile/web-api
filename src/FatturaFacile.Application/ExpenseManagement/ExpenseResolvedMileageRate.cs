// <copyright file="ExpenseResolvedMileageRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The cost per kilometre a jurisdiction applies.</summary>
/// <param name="Source">The table the rate comes from.</param>
/// <param name="RatePerKm">The cost per kilometre.</param>
/// <param name="Currency">The currency.</param>
/// <param name="RatePeriod">The label of the period of the table.</param>
/// <param name="EffectiveDate">The first day the rate applies.</param>
public sealed record ExpenseResolvedMileageRate(string Source, decimal RatePerKm, string Currency, string? RatePeriod, DateOnly? EffectiveDate);
