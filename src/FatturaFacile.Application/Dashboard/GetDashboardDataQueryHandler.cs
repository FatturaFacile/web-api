// <copyright file="GetDashboardDataQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Dashboard.Widgets;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// Handles <see cref="GetDashboardDataQuery"/>. A broken widget does not take the whole dashboard down: it answers
/// without data and with an error text.
/// </summary>
/// <param name="presenter">The layout presenter.</param>
/// <param name="registry">The widgets.</param>
/// <param name="translator">The translator.</param>
/// <param name="clock">The clock.</param>
/// <param name="logger">The logger.</param>
public sealed class GetDashboardDataQueryHandler(
    DashboardLayoutPresenter presenter,
    WidgetRegistry registry,
    ITranslator translator,
    IDateTimeProvider clock,
    ILogger<GetDashboardDataQueryHandler> logger) : IRequestHandler<GetDashboardDataQuery, DashboardDataDto>
{
    private static readonly IReadOnlyDictionary<string, JsonElement> NoSettings = new Dictionary<string, JsonElement>(StringComparer.Ordinal);

    /// <inheritdoc/>
    public Task<DashboardDataDto> Handle(GetDashboardDataQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DashboardDataDto> HandleCoreAsync(GetDashboardDataQuery request, CancellationToken cancellationToken)
    {
        var layout = presenter.Present(await presenter.FindSavedAsync(cancellationToken).ConfigureAwait(false)).WidgetsLayout;
        var settings = layout.ToDictionary(p => p.WidgetId, p => p.Settings, StringComparer.Ordinal);
        var requested = request.RequestedIds();
        IReadOnlyList<string> ids = requested.Count > 0 ? [.. requested.Distinct(StringComparer.Ordinal)] : [.. layout.Select(p => p.WidgetId)];
        var widgets = new List<WidgetDataDto>(ids.Count);
        foreach (var id in ids)
        {
            widgets.Add(await CalculateAsync(registry.Get(id), settings.GetValueOrDefault(id, NoSettings), cancellationToken).ConfigureAwait(false));
        }

        return new DashboardDataDto(widgets, clock.UtcNow);
    }

    private async Task<WidgetDataDto> CalculateAsync(IDashboardWidget widget, IReadOnlyDictionary<string, JsonElement> settings, CancellationToken cancellationToken)
    {
        var title = await WidgetText.TitleAsync(translator, widget, cancellationToken).ConfigureAwait(false);
        try
        {
            var data = await widget.GetDataAsync(settings, cancellationToken).ConfigureAwait(false);
            return new WidgetDataDto(widget.Id, title, widget.Type, settings, data);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "Dashboard widget {Widget} failed.", widget.Id);
            var error = await translator.TranslateAsync("dashboard.errors.widget_failed", locale: null, parameters: null, cancellationToken).ConfigureAwait(false)
                ?? "The widget data could not be calculated.";
            return new WidgetDataDto(widget.Id, title, widget.Type, settings, Data: null) { Error = error };
        }
    }
}
