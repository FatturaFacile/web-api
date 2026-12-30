// <copyright file="DecideAgendaItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Records the decision of the board on an enrolment application put on the agenda.</summary>
/// <param name="ItemId">The point.</param>
/// <param name="Approved">Whether the board approved.</param>
/// <param name="Notes">The notes.</param>
public sealed record DecideAgendaItemCommand(Guid ItemId, bool? Approved, string? Notes) : IRequest<AgendaItemDto>;
