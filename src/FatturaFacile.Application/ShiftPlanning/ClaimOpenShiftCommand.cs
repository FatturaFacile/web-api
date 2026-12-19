// <copyright file="ClaimOpenShiftCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>The signed-in employee claims an open shift of a published roster.</summary>
/// <param name="AssignmentId">The open shift.</param>
public sealed record ClaimOpenShiftCommand(Guid AssignmentId) : ICommand<RosterAssignmentResultDto>, ITransactionalRequest;
