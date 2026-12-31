// <copyright file="GetEventSchemaQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Outbox;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Outbox.Catalog;

/// <summary>Handles <see cref="GetEventSchemaQuery"/>.</summary>
/// <param name="schemas">The catalog.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetEventSchemaQueryHandler(IRepository<EventSchema> schemas, IQueryExecutor executor, IMapper mapper)
    : IRequestHandler<GetEventSchemaQuery, EventSchemaDto>
{
    /// <inheritdoc/>
    public Task<EventSchemaDto> Handle(GetEventSchemaQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EventSchemaDto> HandleCoreAsync(GetEventSchemaQuery request, CancellationToken cancellationToken)
    {
        var query = schemas.Query().Where(s => s.EventType == request.EventType && s.Version == request.Version);
        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return rows.Count == 0
            ? throw OutboxErrors.SchemaNotFound(request.EventType, request.Version)
            : mapper.Map<EventSchemaDto>(rows[0]);
    }
}
