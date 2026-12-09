// <copyright file="TicketLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// A line of a booking as received.
/// </summary>
/// <param name="Size">The harness size.</param>
/// <param name="Quantity">The number of harnesses.</param>
public sealed record TicketLineInput(string? Size, int? Quantity);
