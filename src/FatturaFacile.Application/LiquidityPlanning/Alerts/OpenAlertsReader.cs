// <copyright file="OpenAlertsReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.LiquidityPlanning.Alerts;

/// <summary>Reads the alerts that are open or acknowledged, newest first.</summary>
/// <param name="alerts">The alerts.</param>
/// <param name="mapper">The mapper.</param>
public sealed class OpenAlertsReader(IRepository<LiquidityAlert> alerts, IMapper mapper)
{
    /// <summary>Reads the alerts.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The alerts.</returns>
    public async Task<IReadOnlyList<LiquidityAlertDto>> ReadAsync(CancellationToken cancellationToken)
    {
        var open = await alerts.ListAsync(a => a.Status == LiquidityAlertStatuses.Open || a.Status == LiquidityAlertStatuses.Acknowledged, cancellationToken).ConfigureAwait(false);
        return [.. open.OrderByDescending(a => a.DetectedAt).Select(mapper.Map<LiquidityAlertDto>)];
    }
}
