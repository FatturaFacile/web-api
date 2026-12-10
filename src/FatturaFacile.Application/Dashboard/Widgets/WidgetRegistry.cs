// <copyright file="WidgetRegistry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Dashboard.Widgets;

/// <summary>
/// The widgets available on the home dashboard and the factory layout that places them on the 12 column grid.
/// </summary>
public sealed class WidgetRegistry
{
    /// <summary>The number of columns of the grid.</summary>
    public const int GridColumns = 12;

    private static readonly (string Id, int X, int Y)[] DefaultPositions =
    [
        (RevenueKpiWidget.WidgetId, 0, 0),
        (LowStockWidget.WidgetId, 4, 0),
        (EcommerceSyncStatusWidget.WidgetId, 8, 0),
        (CashFlowTrendWidget.WidgetId, 0, 3),
        (TopSellingProductsWidget.WidgetId, 8, 3),
        (OverdueInvoicesWidget.WidgetId, 0, 7),
    ];

    private readonly Dictionary<string, IDashboardWidget> _widgets = [with(StringComparer.Ordinal)];

    /// <summary>
    /// Initializes a new instance of the <see cref="WidgetRegistry"/> class.
    /// </summary>
    /// <param name="widgets">The widgets; registering an identifier again replaces the previous widget.</param>
    public WidgetRegistry(IEnumerable<IDashboardWidget> widgets)
    {
        ArgumentNullException.ThrowIfNull(widgets);
        foreach (var widget in widgets)
        {
            _widgets[widget.Id] = widget;
        }
    }

    /// <summary>Gets every widget.</summary>
    public IReadOnlyCollection<IDashboardWidget> All => _widgets.Values;

    /// <summary>Gets the identifiers of the widgets.</summary>
    public IReadOnlyCollection<string> Ids => _widgets.Keys;

    /// <summary>Tells whether a widget exists.</summary>
    /// <param name="id">The identifier.</param>
    /// <returns><see langword="true"/> when the widget exists.</returns>
    public bool Has(string? id) => id is not null && _widgets.ContainsKey(id);

    /// <summary>Gets a widget.</summary>
    /// <param name="id">The identifier.</param>
    /// <returns>The widget.</returns>
    /// <exception cref="InvalidOperationException">The widget does not exist.</exception>
    public IDashboardWidget Get(string id) =>
        _widgets.TryGetValue(id, out var widget) ? widget : throw new InvalidOperationException($"Unknown dashboard widget [{id}].");

    /// <summary>
    /// Gets the factory layout: every widget at its default position and size, without custom settings.
    /// </summary>
    /// <returns>The placements.</returns>
    public IReadOnlyList<WidgetPlacementDto> DefaultLayout()
    {
        var layout = new List<WidgetPlacementDto>();
        var bottom = 0;
        foreach (var (id, x, y) in DefaultPositions)
        {
            if (_widgets.TryGetValue(id, out var widget))
            {
                layout.Add(Place(widget, x, y));
                bottom = Math.Max(bottom, y + widget.DefaultHeight);
            }
        }

        // Widgets registered by extensions go below the built-in ones.
        foreach (var widget in _widgets.Values.Where(w => !DefaultPositions.Any(p => string.Equals(p.Id, w.Id, StringComparison.Ordinal))))
        {
            layout.Add(Place(widget, 0, bottom));
            bottom += widget.DefaultHeight;
        }

        return layout;
    }

    private static WidgetPlacementDto Place(IDashboardWidget widget, int x, int y) =>
        new(widget.Id, x, y, widget.DefaultWidth, widget.DefaultHeight, new Dictionary<string, JsonElement>(StringComparer.Ordinal));
}
