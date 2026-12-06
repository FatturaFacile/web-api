// <copyright file="ListActiveAlertsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Operations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Operations.Alerts;

/// <summary>
/// Handles <see cref="ListActiveAlertsQuery"/>.
/// </summary>
/// <param name="alerts">The alert repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListActiveAlertsQueryHandler(IRepository<Alert> alerts, IQueryExecutor executor, IDateTimeProvider clock, IMapper mapper)
    : IRequestHandler<ListActiveAlertsQuery, IReadOnlyList<AlertDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AlertDto>> Handle(ListActiveAlertsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var now = clock.UtcNow;
        var targetType = AlertTargetTypes.ToStoredType(request.AlertableType);
        Guid? targetId = targetType is not null && Guid.TryParse(request.AlertableId, out var parsed) ? parsed : null;

        var query = alerts.Query()
            .Where(a => a.IsActive)
            .Where(a => a.StartsAt == null || a.StartsAt <= now)
            .Where(a => a.EndsAt == null || a.EndsAt >= now)
            .Where(a => a.AlertableId == null || (targetId != null && a.AlertableType == targetType && a.AlertableId == targetId))
            .OrderBy(a => a.Severity == AlertSeverity.Critical ? 0 : a.Severity == AlertSeverity.Warning ? 1 : 2)
            .ThenByDescending(a => a.CreatedAt)
            .ProjectTo<AlertDto>(mapper.ConfigurationProvider);
        return executor.ToListAsync(query, cancellationToken);
    }
}
