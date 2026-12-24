// <copyright file="TaxInterestYearDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>The interest of a calendar year.</summary>
/// <param name="Year">The year.</param>
/// <param name="Days">The number of days.</param>
/// <param name="Amount">The interest.</param>
/// <param name="Segments">The day by day segments.</param>
public sealed record TaxInterestYearDto(int Year, int Days, decimal Amount, IReadOnlyList<TaxInterestSegmentDto> Segments);
