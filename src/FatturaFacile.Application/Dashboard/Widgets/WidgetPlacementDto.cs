// <copyright file="WidgetPlacementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Dashboard.Widgets;

/// <summary>
/// The position and size of a widget on the grid, with its settings.
/// </summary>
/// <param name="WidgetId">The widget.</param>
/// <param name="X">The column, from 0.</param>
/// <param name="Y">The row, from 0.</param>
/// <param name="W">The width in columns.</param>
/// <param name="H">The height in rows.</param>
/// <param name="Settings">The settings of the widget.</param>
public sealed record WidgetPlacementDto(
    [property: JsonPropertyName("widget_id")] string WidgetId,
    [property: JsonPropertyName("x")] int X,
    [property: JsonPropertyName("y")] int Y,
    [property: JsonPropertyName("w")] int W,
    [property: JsonPropertyName("h")] int H,
    [property: JsonPropertyName("settings")] IReadOnlyDictionary<string, JsonElement> Settings);
