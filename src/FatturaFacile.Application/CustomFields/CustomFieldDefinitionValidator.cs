// <copyright file="CustomFieldDefinitionValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.CustomFields;

namespace FatturaFacile.Application.CustomFields;

/// <summary>The shape rules of a definition; the entity, key and type are mandatory only at creation.</summary>
/// <typeparam name="T">The command.</typeparam>
public abstract class CustomFieldDefinitionValidator<T> : CustomFieldValidator<T>
{
    private const int MaxLabel = 160;
    private const int MaxLayoutKey = 64;

    /// <summary>Initializes a new instance of the <see cref="CustomFieldDefinitionValidator{T}"/> class.</summary>
    /// <param name="texts">The texts.</param>
    /// <param name="input">Gets the fields of the command.</param>
    /// <param name="creating">Whether the command creates a field.</param>
    protected CustomFieldDefinitionValidator(CustomFieldTexts texts, Func<T, CustomFieldDefinitionInput> input, bool creating)
        : base(texts)
    {
        Check("entity_type", c => OneOf(input(c).EntityType, creating, CustomFieldEntities.IsKnown));
        Check("key", c => input(c).Key switch
        {
            { HasValue: false } => creating ? "required" : null,
            { Value: null } => creating ? "required" : "string",
            { Value: { } key } => IsKey(key) ? null : "regex",
        });
        Check("label", c => RequiredText(input(c).Label.Value, MaxLabel));
        Check("type", c => OneOf(input(c).Type, creating, CustomFieldTypes.IsKnown));
        Check("config", c => Object(input(c).Config));
        Check("required_rule", c => Object(input(c).RequiredRule));
        Check("visibility_rule", c => Object(input(c).VisibilityRule));
        Check("tab_key", c => input(c).TabKey.Value?.Length > MaxLayoutKey ? "max" : null);
        Check("section_key", c => input(c).SectionKey.Value?.Length > MaxLayoutKey ? "max" : null);
        Check("position", c => Range(input(c).Position.HasValue, input(c).Position.Value, 0, int.MaxValue, "min"));
        Check("grid_span", c => Range(input(c).GridSpan.HasValue, input(c).GridSpan.Value, 1, CustomFieldDefinition.FullWidth, "between"));
        Check("is_required", c => Flag(input(c).IsRequired));
        Check("is_active", c => Flag(input(c).IsActive));
        Check("show_in_grid", c => Flag(input(c).ShowInGrid));
    }

    private static string? OneOf(Optional<string?> field, bool creating, Func<string?, bool> known)
    {
        var missing = creating || field.HasValue ? "required" : null;
        var unknown = known(field.Value) ? null : "in";
        return !field.HasValue || field.Value is null ? missing : unknown;
    }

    private static string? Object(Optional<JsonElement?> field) => CustomFieldJson.IsObjectOrEmpty(field.Value) ? null : "array";

    private static string? Flag(Optional<bool?> field) => field is { HasValue: true, Value: null } ? "boolean" : null;
}
