// <copyright file="DeleteDashboardCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Deletes a dashboard (owner or administrator).</summary>
/// <param name="dashboards">The dashboards.</param>
/// <param name="widgets">The widgets.</param>
/// <param name="shares">The shares.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="access">Who reaches what.</param>
public sealed class DeleteDashboardCommandHandler(
    IRepository<BiDashboard> dashboards,
    IRepository<BiDashboardWidget> widgets,
    IRepository<BiShare> shares,
    IRepository<BiSnapshot> snapshots,
    BiAccess access)
    : IRequestHandler<DeleteDashboardCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteDashboardCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteDashboardCommand request, CancellationToken cancellationToken)
    {
        var dashboard = await dashboards.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.DashboardNotFound();
        await access.RequireControlAsync(dashboard, cancellationToken).ConfigureAwait(false);
        var id = dashboard.Id;
        foreach (var widget in await widgets.ListAsync(w => w.DashboardId == id, cancellationToken).ConfigureAwait(false))
        {
            widgets.Remove(widget);
        }

        foreach (var share in await shares.ListAsync(s => s.ResourceType == BiVocabulary.DashboardResource && s.ResourceId == id, cancellationToken).ConfigureAwait(false))
        {
            shares.Remove(share);
        }

        foreach (var snapshot in await snapshots.ListAsync(s => s.SourceType == BiVocabulary.DashboardResource && s.SourceId == id, cancellationToken).ConfigureAwait(false))
        {
            snapshots.Remove(snapshot);
        }

        dashboards.Remove(dashboard);
        return Unit.Value;
    }
}
