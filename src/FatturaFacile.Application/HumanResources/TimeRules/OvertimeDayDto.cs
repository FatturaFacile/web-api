// <copyright file="OvertimeDayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>The overtime of a day.</summary>
/// <param name="Date">The day, as yyyy-MM-dd.</param>
/// <param name="WorkedMinutes">The minutes worked.</param>
/// <param name="Overtime">The overtime of the daily rules.</param>
public sealed record OvertimeDayDto(string Date, int WorkedMinutes, IReadOnlyList<OvertimeBandDto> Overtime);
