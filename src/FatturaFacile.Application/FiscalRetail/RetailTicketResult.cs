// <copyright file="RetailTicketResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The outcome of selling a ticket.</summary>
/// <param name="Ticket">The ticket.</param>
/// <param name="Created">Whether the sale was registered now; otherwise it already existed.</param>
public sealed record RetailTicketResult(RetailTicketDto Ticket, bool Created);
