// <copyright file="AttDayFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>What the punches of one working day add up to.</summary>
/// <param name="Day">The local day that owns the shift.</param>
/// <param name="WorkedMinutes">The closed working minutes.</param>
/// <param name="BreakMinutes">The closed break minutes.</param>
/// <param name="FirstInAt">The first clock in.</param>
/// <param name="LastOutAt">The last clock out.</param>
/// <param name="State">The state at the end of the day: working, on_break or clocked_out.</param>
/// <param name="IntervalStartedAt">When the open interval started, if the shift is still open.</param>
/// <param name="EventIds">The clock events of the day.</param>
public sealed record AttDayFigures(
    DateOnly Day,
    int WorkedMinutes,
    int BreakMinutes,
    DateTime? FirstInAt,
    DateTime? LastOutAt,
    string State,
    DateTime? IntervalStartedAt,
    IReadOnlyList<Guid> EventIds)
{
    /// <summary>Gets a value indicating whether the shift of the day is still open.</summary>
    public bool IsOpen => !string.Equals(State, AttendanceDays.ClockedOut, StringComparison.Ordinal);

    /// <summary>Gets a value indicating whether the open shift is at work, not on a break.</summary>
    public bool IsWorking => string.Equals(State, AttendanceDays.Working, StringComparison.Ordinal);
}
