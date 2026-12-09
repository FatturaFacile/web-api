// <copyright file="ListTicketsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// Lists the tickets by day, slot time and booking code.
/// </summary>
/// <param name="Date">Only this day, as "yyyy-MM-dd".</param>
/// <param name="Status">Only this state.</param>
public sealed record ListTicketsQuery(string? Date, string? Status) : IRequest<IReadOnlyList<TicketDto>>;
