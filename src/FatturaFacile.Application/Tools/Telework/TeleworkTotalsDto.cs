// <copyright file="TeleworkTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Telework;

/// <summary>The days and hours of a year or a month.</summary>
/// <param name="Month">The month (1-12); <see langword="null"/> for the year.</param>
/// <param name="WorkDays">The working days.</param>
/// <param name="OfficeDays">The days at the workplace.</param>
/// <param name="HomeDays">The full days of telework.</param>
/// <param name="HalfDays">The half days of telework.</param>
/// <param name="TripDays">The business days without return.</param>
/// <param name="OffDays">The absences.</param>
/// <param name="WorkHours">The working hours.</param>
/// <param name="HomeHours">The hours of telework.</param>
/// <param name="SharePercent">The share of telework, rounded up to 2 decimals; <see langword="null"/> without working days.</param>
/// <param name="Level">The position against the limits, see <see cref="TeleworkLevels"/>.</param>
public sealed record TeleworkTotalsDto(
    int? Month,
    int WorkDays,
    int OfficeDays,
    int HomeDays,
    int HalfDays,
    int TripDays,
    int OffDays,
    decimal WorkHours,
    decimal HomeHours,
    decimal? SharePercent,
    string Level);
