// <copyright file="GetTicketByCodeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// Handles <see cref="GetTicketByCodeQuery"/>.
/// </summary>
/// <param name="reader">Reads the tickets.</param>
public sealed class GetTicketByCodeQueryHandler(TicketReader reader) : IRequestHandler<GetTicketByCodeQuery, TicketDto>
{
    /// <inheritdoc/>
    public Task<TicketDto> Handle(GetTicketByCodeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return reader.ByCodeOrTokenAsync(request.CodeOrToken, cancellationToken);
    }
}
