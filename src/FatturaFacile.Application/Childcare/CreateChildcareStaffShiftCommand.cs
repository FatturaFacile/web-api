// <copyright file="CreateChildcareStaffShiftCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Records the hours of a staff member.</summary>
/// <param name="UserId">The staff member.</param>
/// <param name="GroupId">The group.</param>
/// <param name="Date">The day.</param>
/// <param name="StartsAt">Start, HH:mm.</param>
/// <param name="EndsAt">End, HH:mm.</param>
/// <param name="BreakMinutes">The unpaid break.</param>
public sealed record CreateChildcareStaffShiftCommand(Guid? UserId, Guid? GroupId, DateOnly? Date, string? StartsAt, string? EndsAt, int? BreakMinutes) : IRequest<ChildcareStaffShiftDto>;
