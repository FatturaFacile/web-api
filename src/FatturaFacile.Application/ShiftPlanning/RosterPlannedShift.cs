// <copyright file="RosterPlannedShift.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>A shift as the compliance rules see it: who works, from when to when (UTC), with which break and flags.</summary>
/// <param name="AssignmentId">The stored assignment, or null for a candidate.</param>
/// <param name="EmployeeId">The employee.</param>
/// <param name="StartAt">The start (UTC).</param>
/// <param name="EndAt">The end (UTC).</param>
/// <param name="BreakMinutes">The unpaid break.</param>
/// <param name="IsOnCall">Whether the shift is an on-call duty.</param>
/// <param name="NightSurchargeApplicable">Whether the night surcharge applies.</param>
public sealed record RosterPlannedShift(
    Guid? AssignmentId,
    Guid EmployeeId,
    DateTime StartAt,
    DateTime EndAt,
    int BreakMinutes,
    bool IsOnCall,
    bool NightSurchargeApplicable)
{
    /// <summary>Gets the worked minutes: the length without the break.</summary>
    public int WorkedMinutes => Math.Max(0, (int)Math.Round((EndAt - StartAt).TotalMinutes, MidpointRounding.AwayFromZero) - BreakMinutes);

    /// <summary>Tells whether two shifts overlap.</summary>
    /// <param name="other">The other shift.</param>
    /// <returns>True when they share time.</returns>
    public bool Overlaps(RosterPlannedShift other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return StartAt < other.EndAt && other.StartAt < EndAt;
    }
}
