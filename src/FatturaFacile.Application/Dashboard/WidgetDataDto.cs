// <copyright file="WidgetDataDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// The data of one widget, or the reason it could not be calculated.
/// </summary>
/// <param name="Id">The widget.</param>
/// <param name="Title">The translated title.</param>
/// <param name="Type">The kind of visual.</param>
/// <param name="Settings">The settings the data was calculated with.</param>
/// <param name="Data">The data, null when the widget failed.</param>
public sealed record WidgetDataDto(
    string Id,
    string Title,
    string Type,
    IReadOnlyDictionary<string, JsonElement> Settings,
    object? Data)
{
    /// <summary>Gets the translated reason the widget failed; null when it succeeded.</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? Error { get; init; }
}
