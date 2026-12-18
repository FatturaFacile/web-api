// <copyright file="ShiftViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>The shapes in which shifts are shown.</summary>
public static class ShiftViews
{
    /// <summary>Shows a shift as a cell of the board or of the own plan.</summary>
    /// <param name="shift">The shift.</param>
    /// <param name="type">The shift type.</param>
    /// <returns>The cell.</returns>
    public static ShiftCellDto Cell(Shift shift, ShiftType? type)
    {
        ArgumentNullException.ThrowIfNull(shift);
        return new ShiftCellDto
        {
            Id = shift.Id,
            WorkDate = shift.WorkDate,
            ShiftTypeId = shift.ShiftTypeId,
            Code = type?.Code,
            Name = type?.Name,
            Category = type?.Category,
            StartsAt = shift.StartsAt is { } start ? TimeClock.Format(start) : null,
            EndsAt = shift.EndsAt is { } end ? TimeClock.Format(end) : null,
            BreakMinutes = shift.BreakMinutes,
            PlannedMinutes = shift.PlannedMinutes,
            Status = shift.Status,
            Source = shift.Source,
        };
    }
}
