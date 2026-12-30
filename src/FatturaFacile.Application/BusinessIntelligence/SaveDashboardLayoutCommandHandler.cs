// <copyright file="SaveDashboardLayoutCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Checks the whole new grid and saves the moved widgets.</summary>
/// <param name="dashboards">The dashboards.</param>
/// <param name="widgets">The widgets.</param>
/// <param name="access">Who reaches what.</param>
/// <param name="presenter">Builds the DTO.</param>
public sealed class SaveDashboardLayoutCommandHandler(
    IRepository<BiDashboard> dashboards,
    IRepository<BiDashboardWidget> widgets,
    BiAccess access,
    DashboardPresenter presenter)
    : IRequestHandler<SaveDashboardLayoutCommand, DashboardDto>
{
    /// <inheritdoc/>
    public Task<DashboardDto> Handle(SaveDashboardLayoutCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Check(Dictionary<Guid, WidgetLayoutDto> rectangles)
    {
        List<WidgetLayoutDto> placed = [];
        foreach (var (widgetId, rectangle) in rectangles.OrderBy(r => r.Key))
        {
            var field = "layout." + widgetId.ToString("D");
            if (!DashboardGrid.Fits(rectangle))
            {
                throw BiErrors.GridBounds(field);
            }

            if (placed.Exists(other => DashboardGrid.Overlap(rectangle, other)))
            {
                throw BiErrors.Overlap(field);
            }

            placed.Add(rectangle);
        }
    }

    private async Task<DashboardDto> HandleCoreAsync(SaveDashboardLayoutCommand request, CancellationToken cancellationToken)
    {
        var dashboard = await dashboards.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.DashboardNotFound();
        await access.RequireEditAsync(dashboard, BiVocabulary.DashboardResource, cancellationToken).ConfigureAwait(false);
        var id = dashboard.Id;
        var rows = await widgets.ListAsync(w => w.DashboardId == id, cancellationToken).ConfigureAwait(false);
        var byId = rows.ToDictionary(w => w.Id);
        var rectangles = rows.ToDictionary(w => w.Id, w => new WidgetLayoutDto(w.LayoutX, w.LayoutY, w.LayoutW, w.LayoutH));
        var layout = request.Layout!;
        for (var index = 0; index < layout.Count; index++)
        {
            var entry = layout[index];
            var widgetId = entry.Id!.Value;
            if (!byId.ContainsKey(widgetId))
            {
                throw BiErrors.NotInDashboard(string.Create(CultureInfo.InvariantCulture, $"layout.{index}.id"));
            }

            rectangles[widgetId] = new WidgetLayoutDto(entry.X!.Value, entry.Y!.Value, entry.W!.Value, entry.H!.Value);
        }

        Check(rectangles);
        foreach (var widgetId in layout.Select(p => p.Id!.Value))
        {
            var widget = byId[widgetId];
            var rectangle = rectangles[widgetId];
            (widget.LayoutX, widget.LayoutY, widget.LayoutW, widget.LayoutH) = (rectangle.X, rectangle.Y, rectangle.W, rectangle.H);
            widgets.Update(widget);
        }

        return await presenter.PresentAsync(dashboard, rows, cancellationToken).ConfigureAwait(false);
    }
}
