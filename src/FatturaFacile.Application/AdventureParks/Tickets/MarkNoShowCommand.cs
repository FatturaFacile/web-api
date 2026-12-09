// <copyright file="MarkNoShowCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// Marks a ticket as no-show and frees its harnesses in the stock of the slot.
/// </summary>
/// <param name="TicketId">The ticket.</param>
public sealed record MarkNoShowCommand(Guid TicketId) : ICommand<TicketDto>, ITransactionalRequest;
