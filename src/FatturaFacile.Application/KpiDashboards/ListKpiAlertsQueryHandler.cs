// <copyright file="ListKpiAlertsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.KpiDashboards;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Handles <see cref="ListKpiAlertsQuery"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="alerts">The breaches.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListKpiAlertsQueryHandler(
    IRepository<KpiThresholdRule> rules,
    IRepository<KpiThresholdAlert> alerts,
    IQueryExecutor executor,
    IMapper mapper) : IRequestHandler<ListKpiAlertsQuery, KpiAlertsDto>
{
    private const int Latest = 50;

    /// <inheritdoc/>
    public async Task<KpiAlertsDto> Handle(ListKpiAlertsQuery request, CancellationToken cancellationToken)
    {
        var allRules = await rules.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var latest = await executor
            .ToListAsync(alerts.Query().OrderByDescending(a => a.TriggeredAt).ThenByDescending(a => a.Id).Take(Latest), cancellationToken)
            .ConfigureAwait(false);
        return new KpiAlertsDto(
            mapper.Map<List<KpiThresholdRuleDto>>(allRules.OrderBy(r => r.KpiCode, StringComparer.Ordinal).ThenBy(r => r.Id)),
            mapper.Map<List<KpiAlertDto>>(latest));
    }
}
