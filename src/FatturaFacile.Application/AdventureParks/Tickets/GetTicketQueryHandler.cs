// <copyright file="GetTicketQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// Handles <see cref="GetTicketQuery"/>.
/// </summary>
/// <param name="reader">Reads the tickets.</param>
public sealed class GetTicketQueryHandler(TicketReader reader) : IRequestHandler<GetTicketQuery, TicketDto>
{
    /// <inheritdoc/>
    public Task<TicketDto> Handle(GetTicketQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return reader.FreshAsync(request.Id, cancellationToken);
    }
}
