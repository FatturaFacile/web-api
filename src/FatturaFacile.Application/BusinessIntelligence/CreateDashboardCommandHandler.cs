// <copyright file="CreateDashboardCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Stores a new dashboard of the caller.</summary>
/// <param name="dashboards">The dashboards.</param>
/// <param name="access">Who reaches what.</param>
/// <param name="presenter">Builds the DTO.</param>
/// <param name="tenants">The company.</param>
public sealed class CreateDashboardCommandHandler(
    IRepository<BiDashboard> dashboards,
    BiAccess access,
    DashboardPresenter presenter,
    ITenantProvider tenants)
    : IRequestHandler<CreateDashboardCommand, DashboardDto>
{
    /// <inheritdoc/>
    public Task<DashboardDto> Handle(CreateDashboardCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DashboardDto> HandleCoreAsync(CreateDashboardCommand request, CancellationToken cancellationToken)
    {
        var dashboard = new BiDashboard
        {
            OwnerId = access.UserId,
            Name = request.Name!.Trim(),
            Description = request.Description,
            Visibility = request.Visibility ?? BiVocabulary.Private,
            FiltersJson = DashboardFilters.Normalize(request.Filters),
        };
        dashboard.AssignTenant(tenants.TenantId);
        await dashboards.AddAsync(dashboard, cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(dashboard, current: [], cancellationToken).ConfigureAwait(false);
    }
}
