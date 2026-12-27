// <copyright file="ListIncidentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="ListIncidentsQuery"/>.</summary>
/// <param name="incidents">The incidents.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListIncidentsQueryHandler(IRepository<AlertIncident> incidents, IQueryExecutor executor, IMapper mapper)
    : IRequestHandler<ListIncidentsQuery, IReadOnlyList<AlertIncidentDto>>
{
    private const int MaxRows = 50;

    /// <inheritdoc/>
    public Task<IReadOnlyList<AlertIncidentDto>> Handle(ListIncidentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AlertIncidentDto>> HandleCoreAsync(ListIncidentsQuery request, CancellationToken cancellationToken)
    {
        var query = incidents.Query();
        if (string.Equals(request.Status, IncidentStatuses.Active, StringComparison.Ordinal))
        {
            query = query.Where(i => i.Status != IncidentStatuses.Resolved);
        }
        else if (request.Status is { Length: > 0 } status)
        {
            query = query.Where(i => i.Status == status);
        }

        if (request.Severity is { Length: > 0 } severity)
        {
            query = query.Where(i => i.Severity == severity);
        }

        if (Guid.TryParse(request.TenantId, out var tenant))
        {
            query = query.Where(i => i.TenantId == tenant);
        }

        var rows = await executor.ToListAsync(query.OrderByDescending(i => i.OpenedAt).Take(MaxRows), cancellationToken).ConfigureAwait(false);
        return mapper.Map<List<AlertIncidentDto>>(rows);
    }
}
