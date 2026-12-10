// <copyright file="DashboardPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Dashboard;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.Dashboard;

/// <summary>
/// Reads the JSON body of the dashboard layout, reporting values of the wrong type with the validation errors.
/// </summary>
public static class DashboardPayload
{
    private const string LayoutField = "widgets_layout";

    /// <summary>Reads the layout to save.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveDashboardLayoutCommand> SaveAsync(JsonElement body, IValidator<SaveDashboardLayoutCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveDashboardLayoutCommand
        {
            Name = reader.ReadString(body, "name"),
            WidgetsLayout = ReadLayout(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<IReadOnlyList<WidgetPlacementInput>?> ReadLayout(JsonFieldReader reader, JsonElement body)
    {
        var elements = reader.ReadArray(body, LayoutField);
        if (!elements.HasValue)
        {
            return default;
        }

        if (elements.Value is not { } items)
        {
            return new Optional<IReadOnlyList<WidgetPlacementInput>?>(value: null);
        }

        var placements = new List<WidgetPlacementInput>(items.Count);
        for (var index = 0; index < items.Count; index++)
        {
            placements.Add(ReadPlacement(reader, items[index], $"{LayoutField}.{index.ToString(CultureInfo.InvariantCulture)}"));
        }

        return new Optional<IReadOnlyList<WidgetPlacementInput>?>(placements);
    }

    private static WidgetPlacementInput ReadPlacement(JsonFieldReader reader, JsonElement item, string path) =>
        new(
            reader.ReadString(item, "widget_id", $"{path}.widget_id").Value,
            reader.ReadInt(item, "x", $"{path}.x").Value,
            reader.ReadInt(item, "y", $"{path}.y").Value,
            reader.ReadInt(item, "w", $"{path}.w").Value,
            reader.ReadInt(item, "h", $"{path}.h").Value,
            ReadSettings(reader, item, $"{path}.settings"));

    private static Dictionary<string, JsonElement>? ReadSettings(JsonFieldReader reader, JsonElement item, string path)
    {
        if (reader.ReadStructure(item, "settings", path).Value is not { } settings)
        {
            return null;
        }

        if (settings.ValueKind == JsonValueKind.Object)
        {
            return settings.Deserialize<Dictionary<string, JsonElement>>() ?? [with(StringComparer.Ordinal)];
        }

        var items = settings.Deserialize<List<JsonElement>>() ?? [];
        return items.Select((element, position) => (Key: position.ToString(CultureInfo.InvariantCulture), Value: element))
            .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
    }
}
