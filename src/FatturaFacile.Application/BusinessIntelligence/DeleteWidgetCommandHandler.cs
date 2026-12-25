// <copyright file="DeleteWidgetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Removes a widget (whoever can change its dashboard).</summary>
/// <param name="dashboards">The dashboards.</param>
/// <param name="widgets">The widgets.</param>
/// <param name="access">Who reaches what.</param>
public sealed class DeleteWidgetCommandHandler(
    IRepository<BiDashboard> dashboards,
    IRepository<BiDashboardWidget> widgets,
    BiAccess access)
    : IRequestHandler<DeleteWidgetCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteWidgetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteWidgetCommand request, CancellationToken cancellationToken)
    {
        var widget = await widgets.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.WidgetNotFound();
        var dashboard = await dashboards.GetByIdAsync(widget.DashboardId, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.WidgetNotFound();
        await access.RequireEditAsync(dashboard, BiVocabulary.DashboardResource, cancellationToken).ConfigureAwait(false);
        widgets.Remove(widget);
        return Unit.Value;
    }
}
