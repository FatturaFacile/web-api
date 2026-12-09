// <copyright file="RecordBriefingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// Handles <see cref="RecordBriefingCommand"/>.
/// </summary>
/// <param name="reader">Reads the tickets.</param>
/// <param name="waivers">The waivers.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordBriefingCommandHandler(TicketReader reader, IRepository<SafetyWaiver> waivers, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<RecordBriefingCommand, TicketDto>
{
    /// <inheritdoc/>
    public Task<TicketDto> Handle(RecordBriefingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TicketDto> HandleCoreAsync(RecordBriefingCommand command, CancellationToken cancellationToken)
    {
        var ticket = await reader.RequireAsync(command.TicketId, cancellationToken).ConfigureAwait(false);
        var waiver = (await waivers.ListAsync(w => w.TicketId == ticket.Id, cancellationToken).ConfigureAwait(false)).MinBy(w => w.SignedAt)
            ?? throw AdventureParksErrors.NoWaiver(ticket.BookingCode);
        waiver.CompleteBriefing(command.InstructorId!.Value, clock.UtcNow);
        waivers.Update(waiver);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.FreshAsync(ticket.Id, cancellationToken).ConfigureAwait(false);
    }
}
