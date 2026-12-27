// <copyright file="GetAlertRuleQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="GetAlertRuleQuery"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="incidents">The incidents.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetAlertRuleQueryHandler(IRepository<AlertRule> rules, IRepository<AlertIncident> incidents, IMapper mapper)
    : IRequestHandler<GetAlertRuleQuery, AlertRuleDto>
{
    /// <inheritdoc/>
    public Task<AlertRuleDto> Handle(GetAlertRuleQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AlertRuleDto> HandleCoreAsync(GetAlertRuleQuery request, CancellationToken cancellationToken)
    {
        var found = await rules.ListAsync(r => r.Id == request.Id, cancellationToken).ConfigureAwait(false);
        var rule = found.Count > 0 ? found[0] : throw EntityNotFoundException.For("AlertRule", request.Id);
        var open = await incidents.CountAsync(i => i.RuleId == rule.Id && i.Status != IncidentStatuses.Resolved, cancellationToken).ConfigureAwait(false);
        return mapper.Map<AlertRuleDto>(rule) with { OpenIncidents = open };
    }
}
