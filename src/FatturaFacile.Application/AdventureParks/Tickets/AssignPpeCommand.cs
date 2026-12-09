// <copyright file="AssignPpeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// Hands a PPE item to a participant of a ticket, found by its barcode (the serial code). It is not wrapped in a transaction of
/// the pipeline: a refused item that ran out of life still has to be saved as blocked.
/// </summary>
public sealed record AssignPpeCommand : ICommand<TicketDto>
{
    /// <summary>Gets the ticket.</summary>
    public Guid TicketId { get; init; }

    /// <summary>Gets the participant.</summary>
    public Guid? ParticipantId { get; init; }

    /// <summary>Gets the barcode of the item.</summary>
    public string? Barcode { get; init; }
}
