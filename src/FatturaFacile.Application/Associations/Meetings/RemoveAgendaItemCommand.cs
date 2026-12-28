// <copyright file="RemoveAgendaItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Removes a point of the agenda before the meeting is held.</summary>
/// <param name="ItemId">The point.</param>
public sealed record RemoveAgendaItemCommand(Guid ItemId) : IRequest;
