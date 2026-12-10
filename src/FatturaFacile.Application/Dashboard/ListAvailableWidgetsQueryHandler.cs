// <copyright file="ListAvailableWidgetsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Dashboard.Widgets;
using MediatR;

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// Handles <see cref="ListAvailableWidgetsQuery"/>.
/// </summary>
/// <param name="registry">The widgets.</param>
/// <param name="translator">The translator.</param>
public sealed class ListAvailableWidgetsQueryHandler(WidgetRegistry registry, ITranslator translator)
    : IRequestHandler<ListAvailableWidgetsQuery, IReadOnlyList<WidgetDescriptorDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<WidgetDescriptorDto>> Handle(ListAvailableWidgetsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<WidgetDescriptorDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var widgets = new List<WidgetDescriptorDto>(registry.All.Count);
        foreach (var widget in registry.All)
        {
            widgets.Add(new WidgetDescriptorDto(
                widget.Id,
                await WidgetText.TitleAsync(translator, widget, cancellationToken).ConfigureAwait(false),
                await translator.TranslateAsync($"dashboard.widgets.{widget.Id}.description", locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? widget.Description,
                widget.Type,
                new Dictionary<string, int>(StringComparer.Ordinal) { ["w"] = widget.DefaultWidth, ["h"] = widget.DefaultHeight },
                widget.Options.ToDictionary(o => o.Name, o => o.Describe(), StringComparer.Ordinal)));
        }

        return widgets;
    }
}
