// <copyright file="GetDashboardDataQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Handles <see cref="GetDashboardDataQuery"/>.</summary>
/// <param name="dashboards">The dashboards.</param>
/// <param name="access">The access rules.</param>
/// <param name="figures">The figures.</param>
public sealed class GetDashboardDataQueryHandler(IRepository<BiDashboard> dashboards, BiAccess access, DashboardFigures figures)
    : IRequestHandler<GetDashboardDataQuery, IReadOnlyList<WidgetDataDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<WidgetDataDto>> Handle(GetDashboardDataQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<WidgetDataDto>> HandleCoreAsync(GetDashboardDataQuery request, CancellationToken cancellationToken)
    {
        var dashboard = await dashboards.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.DashboardNotFound();
        _ = await access.RequireViewAsync(dashboard, BiVocabulary.DashboardResource, cancellationToken).ConfigureAwait(false);
        var rows = await figures.ReadAsync(dashboard, request.View, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(r => r.Data)];
    }
}
