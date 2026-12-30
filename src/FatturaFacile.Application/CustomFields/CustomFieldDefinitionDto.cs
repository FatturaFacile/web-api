// <copyright file="CustomFieldDefinitionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.CustomFields;

/// <summary>A custom field definition.</summary>
public sealed record CustomFieldDefinitionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the entity.</summary>
    public string EntityType { get; init; } = string.Empty;

    /// <summary>Gets the key.</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Gets the label.</summary>
    public string Label { get; init; } = string.Empty;

    /// <summary>Gets the data type.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets the type specific settings (an object).</summary>
    public JsonElement Config { get; init; }

    /// <summary>Gets the default value.</summary>
    public JsonElement? DefaultValue { get; init; }

    /// <summary>Gets a value indicating whether a value is mandatory.</summary>
    public bool IsRequired { get; init; }

    /// <summary>Gets the rule that makes the value mandatory.</summary>
    public JsonElement? RequiredRule { get; init; }

    /// <summary>Gets the rule that shows the field.</summary>
    public JsonElement? VisibilityRule { get; init; }

    /// <summary>Gets the tab.</summary>
    public string? TabKey { get; init; }

    /// <summary>Gets the section.</summary>
    public string? SectionKey { get; init; }

    /// <summary>Gets the order.</summary>
    public int Position { get; init; }

    /// <summary>Gets the width on the 12 column grid.</summary>
    public int GridSpan { get; init; }

    /// <summary>Gets a value indicating whether the field is in use.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets a value indicating whether lists show the field.</summary>
    public bool ShowInGrid { get; init; }

    /// <summary>Gets when the field was archived.</summary>
    public DateTime? ArchivedAt { get; init; }

    /// <summary>Gets when the field was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when the field was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
