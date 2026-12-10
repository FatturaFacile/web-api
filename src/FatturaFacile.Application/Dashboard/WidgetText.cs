// <copyright file="WidgetText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Dashboard.Widgets;

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// Translated texts of the widgets.
/// </summary>
public static class WidgetText
{
    /// <summary>Gets the translated title of a widget.</summary>
    /// <param name="translator">The translator.</param>
    /// <param name="widget">The widget.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The title, in English when the translation is missing.</returns>
    public static Task<string> TitleAsync(ITranslator translator, IDashboardWidget widget, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(translator);
        ArgumentNullException.ThrowIfNull(widget);
        return TitleCoreAsync(translator, widget, cancellationToken);
    }

    private static async Task<string> TitleCoreAsync(ITranslator translator, IDashboardWidget widget, CancellationToken cancellationToken) =>
        await translator.TranslateAsync($"dashboard.widgets.{widget.Id}.title", locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? widget.Title;
}
