// <copyright file="RefreshKpiCubesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Handles <see cref="RefreshKpiCubesCommand"/>.</summary>
/// <param name="session">The request context.</param>
/// <param name="state">The data versions.</param>
public sealed class RefreshKpiCubesCommandHandler(KpiSession session, KpiCubeState state) : IRequestHandler<RefreshKpiCubesCommand, KpiCubeRefreshDto>
{
    /// <inheritdoc/>
    public Task<KpiCubeRefreshDto> Handle(RefreshKpiCubesCommand request, CancellationToken cancellationToken)
    {
        var (refreshed, version) = state.Refresh(session.TenantId, session.Now);
        return Task.FromResult(new KpiCubeRefreshDto(refreshed, !refreshed, version));
    }
}
