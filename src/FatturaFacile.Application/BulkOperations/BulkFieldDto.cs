// <copyright file="BulkFieldDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>A field of an entity.</summary>
public sealed record BulkFieldDto
{
    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the translation key of the label.</summary>
    public string LabelKey { get; init; } = string.Empty;

    /// <summary>Gets the value type.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether a row needs it.</summary>
    public bool Required { get; init; }

    /// <summary>Gets the example.</summary>
    public string Example { get; init; } = string.Empty;

    /// <summary>Gets the accepted values.</summary>
    public IReadOnlyList<string>? AcceptedValues { get; init; }

    /// <summary>Gets the maximum length.</summary>
    public int? MaxLength { get; init; }

    /// <summary>Gets a value indicating whether a bulk update may change it.</summary>
    public bool BulkUpdatable { get; init; }

    /// <summary>Gets a value indicating whether records may be filtered by it.</summary>
    public bool Filterable { get; init; }
}
