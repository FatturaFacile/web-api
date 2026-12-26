// <copyright file="CustomFieldDefinitionInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CustomFields;

/// <summary>The fields of a create or update request; an absent field stays absent.</summary>
public sealed record CustomFieldDefinitionInput
{
    /// <summary>Gets the entity.</summary>
    public Optional<string?> EntityType { get; init; }

    /// <summary>Gets the key.</summary>
    public Optional<string?> Key { get; init; }

    /// <summary>Gets the label.</summary>
    public Optional<string?> Label { get; init; }

    /// <summary>Gets the data type.</summary>
    public Optional<string?> Type { get; init; }

    /// <summary>Gets the settings.</summary>
    public Optional<JsonElement?> Config { get; init; }

    /// <summary>Gets the default value.</summary>
    public Optional<JsonElement?> DefaultValue { get; init; }

    /// <summary>Gets whether a value is mandatory.</summary>
    public Optional<bool?> IsRequired { get; init; }

    /// <summary>Gets the required rule.</summary>
    public Optional<JsonElement?> RequiredRule { get; init; }

    /// <summary>Gets the visibility rule.</summary>
    public Optional<JsonElement?> VisibilityRule { get; init; }

    /// <summary>Gets the tab.</summary>
    public Optional<string?> TabKey { get; init; }

    /// <summary>Gets the section.</summary>
    public Optional<string?> SectionKey { get; init; }

    /// <summary>Gets the order.</summary>
    public Optional<int?> Position { get; init; }

    /// <summary>Gets the width.</summary>
    public Optional<int?> GridSpan { get; init; }

    /// <summary>Gets whether the field is in use.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets whether lists show the field.</summary>
    public Optional<bool?> ShowInGrid { get; init; }
}
