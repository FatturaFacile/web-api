// <copyright file="ActiveTicket.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.Application.AdventureParks.Slots;

/// <summary>
/// A ticket of the day that holds harnesses, with its lines.
/// </summary>
/// <param name="Ticket">The ticket.</param>
/// <param name="Lines">The harnesses it holds.</param>
public sealed record ActiveTicket(Ticket Ticket, IReadOnlyList<TicketLine> Lines);
