// <copyright file="ListActiveBreachCountdownQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Breaches;

/// <summary>
/// Handles <see cref="ListActiveBreachCountdownQuery"/> (Laravel "BreachIncidentService::activeCountdown").
/// </summary>
/// <param name="incidents">The incident repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListActiveBreachCountdownQueryHandler(IRepository<DataBreachIncident> incidents, IMapper mapper)
    : IRequestHandler<ListActiveBreachCountdownQuery, IReadOnlyList<DataBreachIncidentDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DataBreachIncidentDto>> Handle(ListActiveBreachCountdownQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<DataBreachIncidentDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await incidents.ListAsync(i => i.AuthorityNotifiedAt == null && i.Status != BreachStatuses.Closed, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(i => i.NotificationDeadline72h).ThenBy(i => i.Id).Select(mapper.Map<DataBreachIncidentDto>)];
    }
}
