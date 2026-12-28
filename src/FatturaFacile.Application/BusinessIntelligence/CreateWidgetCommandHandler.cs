// <copyright file="CreateWidgetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Handles <see cref="CreateWidgetCommand"/>.</summary>
/// <param name="dashboards">The dashboards.</param>
/// <param name="widgets">The widgets.</param>
/// <param name="access">The access rules.</param>
/// <param name="source">The source of the widget.</param>
/// <param name="tenants">The tenant.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateWidgetCommandHandler(
    IRepository<BiDashboard> dashboards,
    IRepository<BiDashboardWidget> widgets,
    BiAccess access,
    WidgetSource source,
    ITenantProvider tenants,
    IMapper mapper)
    : IRequestHandler<CreateWidgetCommand, WidgetDto>
{
    /// <inheritdoc/>
    public Task<WidgetDto> Handle(CreateWidgetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Place(BiDashboardWidget widget, WidgetLayoutInput? sent, List<WidgetLayoutDto> taken)
    {
        var width = sent?.W ?? WidgetRules.DefaultWidth;
        var height = sent?.H ?? WidgetRules.DefaultHeight;
        var rectangle = sent is { X: { } x, Y: { } y }
            ? new WidgetLayoutDto(x, y, width, height)
            : WidgetSlots.FirstFree(taken, width, height);
        if (!DashboardGrid.Fits(rectangle))
        {
            throw BiErrors.GridBounds("layout");
        }

        if (taken.Exists(other => DashboardGrid.Overlap(rectangle, other)))
        {
            throw BiErrors.Overlap("layout");
        }

        (widget.LayoutX, widget.LayoutY, widget.LayoutW, widget.LayoutH) = (rectangle.X, rectangle.Y, rectangle.W, rectangle.H);
    }

    private async Task<WidgetDto> HandleCoreAsync(CreateWidgetCommand request, CancellationToken cancellationToken)
    {
        var dashboard = await dashboards.GetByIdAsync(request.DashboardId, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.DashboardNotFound();
        await access.RequireEditAsync(dashboard, BiVocabulary.DashboardResource, cancellationToken).ConfigureAwait(false);
        var id = dashboard.Id;
        var rows = await widgets.ListAsync(w => w.DashboardId == id, cancellationToken).ConfigureAwait(false);
        if (rows.Count >= DashboardGrid.MaxWidgets)
        {
            throw BiErrors.WidgetLimit();
        }

        var input = request.Input;
        var widget = new BiDashboardWidget
        {
            DashboardId = id,
            Title = input.Title.Value!.Trim(),
            WidgetType = input.WidgetType.Value!,
        };
        widget.AssignTenant(tenants.TenantId);
        await source.ApplyAsync(widget, input, cancellationToken).ConfigureAwait(false);
        Place(widget, input.Layout.Value, [.. rows.Select(w => new WidgetLayoutDto(w.LayoutX, w.LayoutY, w.LayoutW, w.LayoutH))]);
        await widgets.AddAsync(widget, cancellationToken).ConfigureAwait(false);
        return mapper.Map<WidgetDto>(widget);
    }
}
