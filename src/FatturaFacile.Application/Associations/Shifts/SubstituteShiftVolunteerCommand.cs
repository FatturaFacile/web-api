// <copyright file="SubstituteShiftVolunteerCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Shifts;

/// <summary>Another volunteer takes the place; the replaced assignment stays as history.</summary>
/// <param name="AssignmentId">The assignment.</param>
/// <param name="VolunteerId">Who takes the place.</param>
public sealed record SubstituteShiftVolunteerCommand(Guid AssignmentId, Guid? VolunteerId) : IRequest<ShiftAssignmentDto>;
