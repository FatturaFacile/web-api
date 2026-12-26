// <copyright file="GetWidgetDataQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Handles <see cref="GetWidgetDataQuery"/>.</summary>
/// <param name="dashboards">The dashboards.</param>
/// <param name="widgets">The widgets.</param>
/// <param name="access">The access rules.</param>
/// <param name="reader">The data reader.</param>
public sealed class GetWidgetDataQueryHandler(
    IRepository<BiDashboard> dashboards,
    IRepository<BiDashboardWidget> widgets,
    BiAccess access,
    WidgetDataReader reader)
    : IRequestHandler<GetWidgetDataQuery, WidgetDataDto>
{
    /// <inheritdoc/>
    public Task<WidgetDataDto> Handle(GetWidgetDataQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WidgetDataDto> HandleCoreAsync(GetWidgetDataQuery request, CancellationToken cancellationToken)
    {
        var widget = await widgets.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.WidgetNotFound();
        var dashboard = await dashboards.GetByIdAsync(widget.DashboardId, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.WidgetNotFound();
        _ = await access.RequireViewAsync(dashboard, BiVocabulary.DashboardResource, cancellationToken).ConfigureAwait(false);
        return await reader.ReadAsync(dashboard, widget, request.View, cancellationToken).ConfigureAwait(false);
    }
}
