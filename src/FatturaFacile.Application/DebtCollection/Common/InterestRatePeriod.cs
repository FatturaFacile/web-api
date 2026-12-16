// <copyright file="InterestRatePeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>A period over which one annual interest rate applies.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day, or <see langword="null"/> while open.</param>
/// <param name="Rate">The annual rate in percent (base plus markup).</param>
public sealed record InterestRatePeriod(DateOnly From, DateOnly? To, decimal Rate);
