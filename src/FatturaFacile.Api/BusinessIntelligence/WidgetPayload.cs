// <copyright file="WidgetPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.BusinessIntelligence;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.BusinessIntelligence;

/// <summary>Reads the body of the widget requests, keeping track of which properties were sent.</summary>
public static class WidgetPayload
{
    /// <summary>Reads the body of a new widget.</summary>
    /// <param name="body">The body.</param>
    /// <param name="dashboardId">The dashboard.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateWidgetCommand> ReadCreateAsync(
        JsonElement body,
        Guid dashboardId,
        IValidator<CreateWidgetCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateWidgetCommand(dashboardId, Read(reader, body));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a change of a widget.</summary>
    /// <param name="body">The body.</param>
    /// <param name="id">The widget.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateWidgetCommand> ReadUpdateAsync(
        JsonElement body,
        Guid id,
        IValidator<UpdateWidgetCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateWidgetCommand(id, Read(reader, body));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static WidgetInput Read(JsonFieldReader reader, JsonElement body) => new(
        reader.ReadString(body, "title"),
        reader.ReadString(body, "widget_type"),
        reader.ReadGuid(body, "saved_query_id"),
        reader.ReadString(body, "dataset"),
        reader.ReadStructure(body, "spec"),
        reader.ReadStringList(body, "calculated_measures"),
        reader.ReadStructure(body, "config"),
        Layout(reader, body));

    private static Optional<WidgetLayoutInput?> Layout(JsonFieldReader reader, JsonElement body)
    {
        var layout = reader.ReadStructure(body, "layout");
        return !layout.HasValue ? default : new Optional<WidgetLayoutInput?>(Rectangle(reader, layout.Value));
    }

    private static WidgetLayoutInput? Rectangle(JsonFieldReader reader, JsonElement? layout) =>
        layout is { ValueKind: JsonValueKind.Object } value
            ? new WidgetLayoutInput(
                reader.ReadInt(value, "x", "layout.x").Value,
                reader.ReadInt(value, "y", "layout.y").Value,
                reader.ReadInt(value, "w", "layout.w").Value,
                reader.ReadInt(value, "h", "layout.h").Value)
            : null;
}
