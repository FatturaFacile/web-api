// <copyright file="IDashboardWidget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Dashboard.Widgets;

/// <summary>
/// A block of the home dashboard that calculates its own data.
/// </summary>
public interface IDashboardWidget
{
    /// <summary>Gets the stable identifier of the widget.</summary>
    public string Id { get; }

    /// <summary>Gets the English title, used when the translation is missing.</summary>
    public string Title { get; }

    /// <summary>Gets the English description, used when the translation is missing.</summary>
    public string Description { get; }

    /// <summary>Gets the kind of visual that shows the data (kpi_card, line_chart, bar_chart, data_table).</summary>
    public string Type { get; }

    /// <summary>Gets the default width in grid columns.</summary>
    public int DefaultWidth { get; }

    /// <summary>Gets the default height in grid rows.</summary>
    public int DefaultHeight { get; }

    /// <summary>Gets the settings the user can change.</summary>
    public IReadOnlyList<WidgetOption> Options { get; }

    /// <summary>Checks settings against <see cref="Options"/>.</summary>
    /// <param name="settings">The settings.</param>
    /// <returns>The error message of every wrong setting, keyed by the name of the setting.</returns>
    public IReadOnlyDictionary<string, string> ValidateSettings(IReadOnlyDictionary<string, JsonElement> settings);

    /// <summary>Calculates the data of the widget.</summary>
    /// <param name="settings">The settings; missing or invalid ones fall back to their default.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The data.</returns>
    public Task<object> GetDataAsync(IReadOnlyDictionary<string, JsonElement> settings, CancellationToken cancellationToken);
}
