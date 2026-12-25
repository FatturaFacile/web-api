// <copyright file="DueCalendarDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics;

/// <summary>Open items by due date.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="Entries">The documents.</param>
/// <param name="Totals">The sums.</param>
public sealed record DueCalendarDto(DateOnly From, DateOnly To, IReadOnlyList<DueCalendarEntryDto> Entries, DueCalendarTotalsDto Totals);
