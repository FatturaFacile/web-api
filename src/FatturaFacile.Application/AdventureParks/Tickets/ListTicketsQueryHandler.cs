// <copyright file="ListTicketsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// Handles <see cref="ListTicketsQuery"/>.
/// </summary>
/// <param name="reader">Reads the tickets.</param>
public sealed class ListTicketsQueryHandler(TicketReader reader) : IRequestHandler<ListTicketsQuery, IReadOnlyList<TicketDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<TicketDto>> Handle(ListTicketsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var date = ParkDay.ParseOrNull(request.Date);
        return reader.ListAsync(date, string.IsNullOrEmpty(request.Status) ? null : request.Status, cancellationToken);
    }
}
