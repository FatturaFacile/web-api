// <copyright file="GetTicketQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// Gets a ticket with its participants and equipment.
/// </summary>
/// <param name="Id">The ticket.</param>
public sealed record GetTicketQuery(Guid Id) : IRequest<TicketDto>;
