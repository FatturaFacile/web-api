// <copyright file="UpdateDashboardCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Changes a dashboard (owner or members with edit access).</summary>
/// <param name="dashboards">The dashboards.</param>
/// <param name="shares">The shares.</param>
/// <param name="access">Who reaches what.</param>
/// <param name="presenter">Builds the DTO.</param>
public sealed class UpdateDashboardCommandHandler(
    IRepository<BiDashboard> dashboards,
    IRepository<BiShare> shares,
    BiAccess access,
    DashboardPresenter presenter)
    : IRequestHandler<UpdateDashboardCommand, DashboardDto>
{
    /// <inheritdoc/>
    public Task<DashboardDto> Handle(UpdateDashboardCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DashboardDto> HandleCoreAsync(UpdateDashboardCommand request, CancellationToken cancellationToken)
    {
        var dashboard = await dashboards.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.DashboardNotFound();
        await access.RequireEditAsync(dashboard, BiVocabulary.DashboardResource, cancellationToken).ConfigureAwait(false);
        if (request.Name.HasValue)
        {
            dashboard.Name = request.Name.Value!.Trim();
        }

        if (request.Description.HasValue)
        {
            dashboard.Description = request.Description.Value;
        }

        if (request.Filters.HasValue)
        {
            dashboard.FiltersJson = DashboardFilters.Normalize(request.Filters.Value);
        }

        if (request.Visibility.HasValue)
        {
            var id = dashboard.Id;
            var isShared = !string.Equals(request.Visibility.Value, BiVocabulary.Company, StringComparison.Ordinal)
                && await shares.AnyAsync(s => s.ResourceType == BiVocabulary.DashboardResource && s.ResourceId == id, cancellationToken).ConfigureAwait(false);
            dashboard.Visibility = isShared ? BiVocabulary.Shared : request.Visibility.Value!;
        }

        dashboards.Update(dashboard);
        return await presenter.PresentAsync(dashboard, current: null, cancellationToken).ConfigureAwait(false);
    }
}
