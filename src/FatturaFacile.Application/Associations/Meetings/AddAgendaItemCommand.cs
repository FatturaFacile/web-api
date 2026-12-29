// <copyright file="AddAgendaItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Adds a point to the agenda.</summary>
/// <param name="MeetingId">The meeting.</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
public sealed record AddAgendaItemCommand(Guid MeetingId, string? Title, string? Description) : IRequest<AgendaItemDto>;
