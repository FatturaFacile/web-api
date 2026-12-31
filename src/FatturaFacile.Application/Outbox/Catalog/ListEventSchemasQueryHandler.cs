// <copyright file="ListEventSchemasQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Outbox;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Outbox.Catalog;

/// <summary>Handles <see cref="ListEventSchemasQuery"/>.</summary>
/// <param name="schemas">The catalog.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListEventSchemasQueryHandler(IRepository<EventSchema> schemas, IQueryExecutor executor, IMapper mapper)
    : IRequestHandler<ListEventSchemasQuery, IReadOnlyList<EventSchemaSummaryDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<EventSchemaSummaryDto>> Handle(ListEventSchemasQuery request, CancellationToken cancellationToken)
    {
        var rows = await executor.ToListAsync(schemas.Query().OrderBy(s => s.EventType).ThenBy(s => s.Version), cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(mapper.Map<EventSchemaSummaryDto>)];
    }
}
