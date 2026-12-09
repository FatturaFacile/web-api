// <copyright file="RecordBriefingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// Records the safety briefing given by an instructor after the waiver.
/// </summary>
public sealed record RecordBriefingCommand : ICommand<TicketDto>, ITransactionalRequest
{
    /// <summary>Gets the ticket.</summary>
    public Guid TicketId { get; init; }

    /// <summary>Gets the instructor.</summary>
    public Guid? InstructorId { get; init; }
}
