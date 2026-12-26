// <copyright file="MigrationTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.DataMigration;

/// <summary>A column mapping template.</summary>
public sealed record MigrationTemplateDto
{
    /// <summary>Gets the template.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the tenant; null for a system preset.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the source system.</summary>
    public string SourceSystem { get; init; } = string.Empty;

    /// <summary>Gets the target entity.</summary>
    public string EntityType { get; init; } = string.Empty;

    /// <summary>Gets the mapping of every field.</summary>
    public JsonElement? ColumnMappingsJson { get; init; }

    /// <summary>Gets the formats.</summary>
    public JsonElement? ValueTransformationsJson { get; init; }

    /// <summary>Gets a value indicating whether the template is built in.</summary>
    public bool IsSystemPreset { get; init; }

    /// <summary>Gets when it was saved.</summary>
    public DateTime? CreatedAt { get; init; }
}
