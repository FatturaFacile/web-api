// <copyright file="ReturnPpeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// Takes the equipment back (every open assignment when no barcode is given). Each item goes back to the stock with one more
/// rental cycle and the hours of use (by default the length of the slot); the ticket is RETURNED once nothing is left out.
/// </summary>
public sealed record ReturnPpeCommand : ICommand<TicketDto>, ITransactionalRequest
{
    /// <summary>Gets the ticket.</summary>
    public Guid TicketId { get; init; }

    /// <summary>Gets the barcodes of the items that come back.</summary>
    public IReadOnlyList<string>? Barcodes { get; init; }

    /// <summary>Gets the hours of use of each item, the length of the slot when empty.</summary>
    public decimal? UsageHours { get; init; }
}
