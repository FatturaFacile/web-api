// <copyright file="ChildcareStaffShiftDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>The hours of a staff member on a day.</summary>
/// <param name="Id">The shift.</param>
/// <param name="UserId">The staff member.</param>
/// <param name="GroupId">The group.</param>
/// <param name="Date">The day.</param>
/// <param name="StartsAt">Start, HH:mm.</param>
/// <param name="EndsAt">End, HH:mm.</param>
/// <param name="BreakMinutes">The unpaid break.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it was changed.</param>
public sealed record ChildcareStaffShiftDto(Guid Id, Guid UserId, Guid? GroupId, DateOnly Date, string StartsAt, string EndsAt, int BreakMinutes, DateTime? CreatedAt, DateTime? UpdatedAt);
