// <copyright file="TeleworkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Telework;

/// <summary>The result of a telework calculation.</summary>
/// <param name="Year">The calendar year.</param>
/// <param name="Rules">The limits.</param>
/// <param name="Totals">The totals of the year.</param>
/// <param name="DaysLeft">The telework days still possible within the tax limit, negative when over, in half days.</param>
/// <param name="HoursLeft">The same in hours.</param>
/// <param name="TripLimitExceeded">Whether there are more days without return than tolerated.</param>
/// <param name="Months">The totals of each month.</param>
/// <param name="Calendar">Every day of the year.</param>
public sealed record TeleworkDto(
    int Year,
    TeleworkRulesDto Rules,
    TeleworkTotalsDto Totals,
    decimal DaysLeft,
    decimal HoursLeft,
    bool TripLimitExceeded,
    IReadOnlyList<TeleworkTotalsDto> Months,
    IReadOnlyList<TeleworkCalendarDayDto> Calendar);
