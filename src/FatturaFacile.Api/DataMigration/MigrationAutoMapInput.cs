// <copyright file="MigrationAutoMapInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Api.DataMigration;

/// <summary>The body of an auto-map request.</summary>
public sealed record MigrationAutoMapInput
{
    /// <summary>Gets the template to apply.</summary>
    public Guid? TemplateId { get; init; }

    /// <summary>Gets the mappings replacing the detected ones.</summary>
    public IReadOnlyDictionary<string, Dictionary<string, JsonElement>>? MappingsByEntity { get; init; }

    /// <summary>Gets the formats replacing the detected ones.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ValueTransformations { get; init; }
}
