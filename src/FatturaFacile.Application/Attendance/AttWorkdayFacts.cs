// <copyright file="AttWorkdayFacts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The minutes of one working day computed from its punches; a shift belongs to the day of its clock in.</summary>
/// <param name="Day">The local day.</param>
/// <param name="WorkedMinutes">The worked minutes.</param>
/// <param name="BreakMinutes">The minutes of break.</param>
/// <param name="FirstInAt">The first clock in, in UTC.</param>
/// <param name="LastOutAt">The last clock out, in UTC.</param>
/// <param name="Open">Whether the shift has no clock out.</param>
/// <param name="NightMinutes">The worked minutes inside the night window.</param>
/// <param name="SundayHolidayMinutes">The worked minutes on a Sunday or a public holiday.</param>
/// <param name="EventIds">The punches of the shift.</param>
public sealed record AttWorkdayFacts(
    DateOnly Day,
    int WorkedMinutes,
    int BreakMinutes,
    DateTime? FirstInAt,
    DateTime? LastOutAt,
    bool Open,
    int NightMinutes,
    int SundayHolidayMinutes,
    IReadOnlyList<Guid> EventIds);
