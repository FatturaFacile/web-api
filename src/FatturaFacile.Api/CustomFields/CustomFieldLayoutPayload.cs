// <copyright file="CustomFieldLayoutPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.CustomFields;
using FluentValidation;

namespace FatturaFacile.Api.CustomFields;

/// <summary>Reads the body of a saved form layout.</summary>
public static class CustomFieldLayoutPayload
{
    /// <summary>Builds the command.</summary>
    /// <param name="entity">The entity of the route.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveCustomFieldLayoutCommand> ReadAsync(string entity, JsonElement body, IValidator<SaveCustomFieldLayoutCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var layout = reader.ReadStructure(body, "layout").Value ?? default;
        var tabs = reader.ReadArray(layout, "tabs", "layout.tabs").Value;
        var command = new SaveCustomFieldLayoutCommand(
            entity,
            tabs is null ? null : [.. tabs.Select((tab, index) => ReadTab(reader, tab, string.Create(CultureInfo.InvariantCulture, $"layout.tabs.{index}.")))]);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static CustomFieldLayoutTabInput ReadTab(JsonFieldReader reader, JsonElement tab, string prefix)
    {
        var sections = reader.ReadArray(tab, "sections", prefix + "sections").Value;
        List<CustomFieldLayoutSectionInput>? read = sections is null
            ? null
            : [.. sections.Select((s, index) => ReadSection(reader, s, string.Create(CultureInfo.InvariantCulture, $"{prefix}sections.{index}.")))];
        return new CustomFieldLayoutTabInput(
            reader.ReadString(tab, "key", prefix + "key").Value,
            reader.ReadString(tab, "label", prefix + "label").Value,
            read);
    }

    private static CustomFieldLayoutSectionInput ReadSection(JsonFieldReader reader, JsonElement section, string prefix) => new(
        reader.ReadString(section, "key", prefix + "key").Value,
        reader.ReadString(section, "label", prefix + "label").Value,
        reader.ReadBoolean(section, "collapsible", prefix + "collapsible").Value,
        reader.ReadBoolean(section, "collapsed", prefix + "collapsed").Value,
        reader.ReadInt(section, "columns", prefix + "columns").Value,
        Fields(reader, section, prefix + "fields"));

    private static List<string>? Fields(JsonFieldReader reader, JsonElement section, string errorKey)
    {
        var items = reader.ReadArray(section, "fields", errorKey).Value;
        return items is null ? null : [.. items.Select(i => i.ValueKind == JsonValueKind.String ? i.GetString()!.Trim() : i.GetRawText())];
    }
}
