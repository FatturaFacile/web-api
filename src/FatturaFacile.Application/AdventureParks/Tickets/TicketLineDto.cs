// <copyright file="TicketLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// The harnesses of one size held by a ticket.
/// </summary>
/// <param name="Size">The size.</param>
/// <param name="Quantity">The number of harnesses.</param>
public sealed record TicketLineDto(string Size, int Quantity);
