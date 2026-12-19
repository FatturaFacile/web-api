// <copyright file="TravelPerDiemResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Travel;

/// <summary>The per-diem days of a trip with their totals.</summary>
/// <param name="Days">The days in calendar order.</param>
/// <param name="Totals">The totals.</param>
public sealed record TravelPerDiemResultDto(IReadOnlyList<TravelPerDiemDayDto> Days, TravelPerDiemTotalsDto Totals);
