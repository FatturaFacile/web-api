// <copyright file="BookTicketCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// Books a timed slot and holds the harnesses of the sizes asked for in its stock.
/// </summary>
public sealed record BookTicketCommand : ICommand<TicketDto>, ITransactionalRequest
{
    /// <summary>Gets the slot.</summary>
    public Guid? SlotId { get; init; }

    /// <summary>Gets the day.</summary>
    public DateOnly? SlotDate { get; init; }

    /// <summary>Gets the contact person.</summary>
    public string? ContactName { get; init; }

    /// <summary>Gets the contact e-mail.</summary>
    public string? ContactEmail { get; init; }

    /// <summary>Gets the contact phone.</summary>
    public string? ContactPhone { get; init; }

    /// <summary>Gets the payment state, pending when empty.</summary>
    public string? PaymentStatus { get; init; }

    /// <summary>Gets the harnesses to hold.</summary>
    public IReadOnlyList<TicketLineInput>? Lines { get; init; }
}
