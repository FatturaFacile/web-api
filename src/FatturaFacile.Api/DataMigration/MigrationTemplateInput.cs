// <copyright file="MigrationTemplateInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Api.DataMigration;

/// <summary>The body of a new mapping template.</summary>
public sealed record MigrationTemplateInput
{
    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the source system.</summary>
    public string? SourceSystem { get; init; }

    /// <summary>Gets the target entity.</summary>
    public string? EntityType { get; init; }

    /// <summary>Gets the column or mapping object of every field.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ColumnMappings { get; init; }

    /// <summary>Gets the formats.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ValueTransformations { get; init; }
}
