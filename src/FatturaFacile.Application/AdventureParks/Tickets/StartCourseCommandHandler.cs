// <copyright file="StartCourseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// Handles <see cref="StartCourseCommand"/>.
/// </summary>
/// <param name="reader">Reads the tickets.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class StartCourseCommandHandler(TicketReader reader, IUnitOfWork unitOfWork) : IRequestHandler<StartCourseCommand, TicketDto>
{
    /// <inheritdoc/>
    public Task<TicketDto> Handle(StartCourseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.TicketId, cancellationToken);
    }

    private async Task<TicketDto> HandleCoreAsync(Guid ticketId, CancellationToken cancellationToken)
    {
        var ticket = await reader.RequireAsync(ticketId, cancellationToken).ConfigureAwait(false);
        ticket.StartCourse();
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.FreshAsync(ticketId, cancellationToken).ConfigureAwait(false);
    }
}
