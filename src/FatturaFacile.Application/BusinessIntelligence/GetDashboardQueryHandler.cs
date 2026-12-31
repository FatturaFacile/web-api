// <copyright file="GetDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Gets a dashboard the caller can open.</summary>
/// <param name="dashboards">The dashboards.</param>
/// <param name="access">Who reaches what.</param>
/// <param name="presenter">Builds the DTO.</param>
public sealed class GetDashboardQueryHandler(IRepository<BiDashboard> dashboards, BiAccess access, DashboardPresenter presenter)
    : IRequestHandler<GetDashboardQuery, DashboardDto>
{
    /// <inheritdoc/>
    public Task<DashboardDto> Handle(GetDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DashboardDto> HandleCoreAsync(GetDashboardQuery request, CancellationToken cancellationToken)
    {
        var dashboard = await dashboards.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.DashboardNotFound();
        _ = await access.RequireViewAsync(dashboard, BiVocabulary.DashboardResource, cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(dashboard, current: null, cancellationToken).ConfigureAwait(false);
    }
}
