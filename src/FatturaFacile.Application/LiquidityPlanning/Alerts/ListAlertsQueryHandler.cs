// <copyright file="ListAlertsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LiquidityPlanning.Alerts;

/// <summary>Handles <see cref="ListAlertsQuery"/>.</summary>
/// <param name="alerts">The alerts.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListAlertsQueryHandler(IRepository<LiquidityAlert> alerts, IMapper mapper)
    : IRequestHandler<ListAlertsQuery, IReadOnlyList<LiquidityAlertDto>>
{
    private const int Limit = 200;

    /// <inheritdoc/>
    public Task<IReadOnlyList<LiquidityAlertDto>> Handle(ListAlertsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<LiquidityAlertDto>> HandleCoreAsync(ListAlertsQuery request, CancellationToken cancellationToken)
    {
        var status = request.Status.Value;
        var found = status is null
            ? await alerts.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)
            : await alerts.ListAsync(a => a.Status == status, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderByDescending(a => a.DetectedAt).Take(Limit).Select(mapper.Map<LiquidityAlertDto>)];
    }
}
