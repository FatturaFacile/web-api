// <copyright file="ListAlertRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="ListAlertRulesQuery"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="incidents">The incidents.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListAlertRulesQueryHandler(IRepository<AlertRule> rules, IRepository<AlertIncident> incidents, IMapper mapper)
    : IRequestHandler<ListAlertRulesQuery, IReadOnlyList<AlertRuleDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<AlertRuleDto>> Handle(ListAlertRulesQuery request, CancellationToken cancellationToken)
    {
        var rows = await rules.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var open = await incidents.ListAsync(i => i.Status != IncidentStatuses.Resolved, cancellationToken).ConfigureAwait(false);
        var counts = open.Where(i => i.RuleId is not null).GroupBy(i => i.RuleId!.Value).ToDictionary(g => g.Key, g => g.Count());
        return [.. rows.OrderBy(r => r.CreatedAt).Select(r => mapper.Map<AlertRuleDto>(r) with { OpenIncidents = counts.GetValueOrDefault(r.Id) })];
    }
}
