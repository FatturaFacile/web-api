// <copyright file="StartCourseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// Sends an equipped group on the course.
/// </summary>
/// <param name="TicketId">The ticket.</param>
public sealed record StartCourseCommand(Guid TicketId) : ICommand<TicketDto>, ITransactionalRequest;
