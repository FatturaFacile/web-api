// <copyright file="ListRetailChannelEventsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="ListRetailChannelEventsQuery"/>.</summary>
/// <param name="events">The events.</param>
/// <param name="executor">The query executor.</param>
public sealed class ListRetailChannelEventsQueryHandler(IRepository<RetailChannelEvent> events, IQueryExecutor executor)
    : IRequestHandler<ListRetailChannelEventsQuery, RetailChannelEventsDto>
{
    private const int DefaultLimit = 50;

    /// <inheritdoc/>
    public Task<RetailChannelEventsDto> Handle(ListRetailChannelEventsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static RetailChannelEventDto Present(RetailChannelEvent row)
    {
        using var payload = JsonDocument.Parse(row.PayloadJson);
        return new RetailChannelEventDto(row.Sequence, row.Type, row.Channel, payload.RootElement.Clone(), row.OccurredAt);
    }

    private async Task<RetailChannelEventsDto> HandleCoreAsync(ListRetailChannelEventsQuery request, CancellationToken cancellationToken)
    {
        var source = events.Query();
        if (request.Type is { } type)
        {
            source = source.Where(e => e.Type == type);
        }

        var limit = request.Limit ?? DefaultLimit;
        IReadOnlyList<RetailChannelEvent> rows;
        if (request.Latest)
        {
            var newest = await executor.ToListAsync(source.OrderByDescending(e => e.Sequence).Take(limit), cancellationToken).ConfigureAwait(false);
            rows = [.. newest.Reverse()];
        }
        else
        {
            if (request.After is { } after)
            {
                source = source.Where(e => e.Sequence > after);
            }

            rows = await executor.ToListAsync(source.OrderBy(e => e.Sequence).Take(limit), cancellationToken).ConfigureAwait(false);
        }

        return new RetailChannelEventsDto([.. rows.Select(Present)], rows.Count > 0 ? rows[^1].Sequence : request.After);
    }
}
