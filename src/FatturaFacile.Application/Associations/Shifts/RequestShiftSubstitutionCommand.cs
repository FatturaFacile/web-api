// <copyright file="RequestShiftSubstitutionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Shifts;

/// <summary>The volunteer cannot come and a substitute is needed.</summary>
/// <param name="AssignmentId">The assignment.</param>
public sealed record RequestShiftSubstitutionCommand(Guid AssignmentId) : IRequest<ShiftAssignmentDto>;
