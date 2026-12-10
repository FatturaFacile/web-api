// <copyright file="WidgetPlacementInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// A placement of a widget as received; a missing field is null and rejected by the validator.
/// </summary>
/// <param name="WidgetId">The widget.</param>
/// <param name="X">The column.</param>
/// <param name="Y">The row.</param>
/// <param name="W">The width in columns.</param>
/// <param name="H">The height in rows.</param>
/// <param name="Settings">The settings, or null.</param>
public sealed record WidgetPlacementInput(
    string? WidgetId,
    int? X,
    int? Y,
    int? W,
    int? H,
    IReadOnlyDictionary<string, JsonElement>? Settings);
