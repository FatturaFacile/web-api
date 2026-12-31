// <copyright file="UpdateWidgetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Handles <see cref="UpdateWidgetCommand"/>.</summary>
/// <param name="dashboards">The dashboards.</param>
/// <param name="widgets">The widgets.</param>
/// <param name="access">The access rules.</param>
/// <param name="source">The source of the widget.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateWidgetCommandHandler(
    IRepository<BiDashboard> dashboards,
    IRepository<BiDashboardWidget> widgets,
    BiAccess access,
    WidgetSource source,
    IMapper mapper)
    : IRequestHandler<UpdateWidgetCommand, WidgetDto>
{
    /// <inheritdoc/>
    public Task<WidgetDto> Handle(UpdateWidgetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WidgetDto> HandleCoreAsync(UpdateWidgetCommand request, CancellationToken cancellationToken)
    {
        var widget = await widgets.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.WidgetNotFound();
        var dashboard = await dashboards.GetByIdAsync(widget.DashboardId, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.WidgetNotFound();
        await access.RequireEditAsync(dashboard, BiVocabulary.DashboardResource, cancellationToken).ConfigureAwait(false);
        var input = request.Input;
        widget.Title = input.Title.HasValue ? input.Title.Value!.Trim() : widget.Title;
        widget.WidgetType = input.WidgetType.HasValue ? input.WidgetType.Value! : widget.WidgetType;
        await source.ApplyAsync(widget, input, cancellationToken).ConfigureAwait(false);
        if (input.Layout.Value is { } sent)
        {
            await MoveAsync(widget, sent, cancellationToken).ConfigureAwait(false);
        }

        widgets.Update(widget);
        return mapper.Map<WidgetDto>(widget);
    }

    private async Task MoveAsync(BiDashboardWidget widget, WidgetLayoutInput sent, CancellationToken cancellationToken)
    {
        var rectangle = new WidgetLayoutDto(sent.X ?? widget.LayoutX, sent.Y ?? widget.LayoutY, sent.W ?? widget.LayoutW, sent.H ?? widget.LayoutH);
        if (!DashboardGrid.Fits(rectangle))
        {
            throw BiErrors.GridBounds("layout");
        }

        var (dashboardId, id) = (widget.DashboardId, widget.Id);
        var others = await widgets.ListAsync(w => w.DashboardId == dashboardId && w.Id != id, cancellationToken).ConfigureAwait(false);
        if (others.Any(o => DashboardGrid.Overlap(rectangle, new WidgetLayoutDto(o.LayoutX, o.LayoutY, o.LayoutW, o.LayoutH))))
        {
            throw BiErrors.Overlap("layout");
        }

        (widget.LayoutX, widget.LayoutY, widget.LayoutW, widget.LayoutH) = (rectangle.X, rectangle.Y, rectangle.W, rectangle.H);
    }
}
