// <copyright file="TaxInterestSegmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Interest over days that share a calendar year and a rate.</summary>
/// <param name="Year">The year.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="Days">The number of days.</param>
/// <param name="DaysInYear">The days of the year.</param>
/// <param name="AnnualPercent">The annual rate.</param>
/// <param name="Amount">The interest, rounded to cents.</param>
public sealed record TaxInterestSegmentDto(int Year, DateOnly From, DateOnly To, int Days, int DaysInYear, decimal AnnualPercent, decimal Amount);
