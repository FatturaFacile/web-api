// <copyright file="GetTicketByCodeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// Scanner lookup: gets a ticket by its booking code or its public token.
/// </summary>
/// <param name="CodeOrToken">The booking code (any case) or the public token.</param>
public sealed record GetTicketByCodeQuery(string CodeOrToken) : IRequest<TicketDto>;
