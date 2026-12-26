// <copyright file="BulkEntityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>An entity of the bulk engine.</summary>
public sealed record BulkEntityDto
{
    /// <summary>Gets the key.</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Gets the translation key of the name.</summary>
    public string LabelKey { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether files may be imported.</summary>
    public bool Importable { get; init; }

    /// <summary>Gets a value indicating whether records may be exported.</summary>
    public bool Exportable { get; init; }

    /// <summary>Gets a value indicating whether records may be changed in bulk.</summary>
    public bool BulkUpdatable { get; init; }

    /// <summary>Gets the fields.</summary>
    public IReadOnlyList<BulkFieldDto> Fields { get; init; } = [];

    /// <summary>Gets the duplicate keys.</summary>
    public IReadOnlyList<BulkDedupeKeyDto> DedupeKeys { get; init; } = [];
}
