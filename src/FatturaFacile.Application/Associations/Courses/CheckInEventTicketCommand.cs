// <copyright file="CheckInEventTicketCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Checks a ticket in at the entrance of an event.</summary>
/// <param name="CourseId">The event.</param>
/// <param name="TicketCode">The ticket code.</param>
public sealed record CheckInEventTicketCommand(
    Guid CourseId,
    string? TicketCode) : IRequest<EventRegistrationDto>;
