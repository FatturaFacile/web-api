// <copyright file="CustomFieldDefinitionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.CustomFields;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.CustomFields;

/// <summary>Reads the bodies of the definition requests.</summary>
public static class CustomFieldDefinitionPayload
{
    /// <summary>Builds the create command.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateCustomFieldDefinitionCommand> CreateAsync(JsonElement body, IValidator<CreateCustomFieldDefinitionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new CreateCustomFieldDefinitionCommand(Input(reader, body)), validator, cancellationToken);
    }

    /// <summary>Builds the update command.</summary>
    /// <param name="id">The definition.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateCustomFieldDefinitionCommand> UpdateAsync(Guid id, JsonElement body, IValidator<UpdateCustomFieldDefinitionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new UpdateCustomFieldDefinitionCommand(id, Input(reader, body)), validator, cancellationToken);
    }

    /// <summary>Builds the reorder command.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReorderCustomFieldDefinitionsCommand> ReorderAsync(JsonElement body, IValidator<ReorderCustomFieldDefinitionsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var entity = reader.ReadString(body, "entity_type").Value;
        var items = reader.ReadArray(body, "items").Value ?? [];
        var command = new ReorderCustomFieldDefinitionsCommand(
            entity,
            [.. items.Select((item, index) => OrderItem(reader, item, string.Create(CultureInfo.InvariantCulture, $"items.{index}.")))]);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static CustomFieldOrderItem OrderItem(JsonFieldReader reader, JsonElement item, string prefix) => new()
    {
        Id = reader.ReadGuid(item, "id", prefix + "id").Value,
        Position = reader.ReadInt(item, "position", prefix + "position"),
        TabKey = reader.ReadString(item, "tab_key", prefix + "tab_key"),
        SectionKey = reader.ReadString(item, "section_key", prefix + "section_key"),
    };

    private static CustomFieldDefinitionInput Input(JsonFieldReader reader, JsonElement body) => new()
    {
        EntityType = reader.ReadString(body, "entity_type"),
        Key = reader.ReadString(body, "key"),
        Label = reader.ReadString(body, "label"),
        Type = reader.ReadString(body, "type"),
        Config = reader.ReadStructure(body, "config"),
        DefaultValue = Any(body, "default_value"),
        IsRequired = reader.ReadBoolean(body, "is_required"),
        RequiredRule = reader.ReadStructure(body, "required_rule"),
        VisibilityRule = reader.ReadStructure(body, "visibility_rule"),
        TabKey = reader.ReadString(body, "tab_key"),
        SectionKey = reader.ReadString(body, "section_key"),
        Position = reader.ReadInt(body, "position"),
        GridSpan = reader.ReadInt(body, "grid_span"),
        IsActive = reader.ReadBoolean(body, "is_active"),
        ShowInGrid = reader.ReadBoolean(body, "show_in_grid"),
    };

    private static Optional<JsonElement?> Any(JsonElement body, string name)
    {
        return body.ValueKind == JsonValueKind.Object && body.TryGetProperty(name, out var value)
            ? new Optional<JsonElement?>(Detached(value))
            : default;
    }

    private static JsonElement? Detached(JsonElement value) => value.ValueKind == JsonValueKind.Null ? null : value.Clone();
}
