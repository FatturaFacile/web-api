// <copyright file="BulkEntityDefinition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The schema of one bulk entity.</summary>
/// <param name="Key">The entity key.</param>
/// <param name="Fields">The fields.</param>
public sealed record BulkEntityDefinition(string Key, IReadOnlyList<BulkField> Fields)
{
    /// <summary>Gets the duplicate keys: every field of a key must match.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> DedupeKeys { get; init; } = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);

    /// <summary>Gets a value indicating whether files may be imported.</summary>
    public bool Importable { get; init; } = true;

    /// <summary>Gets a value indicating whether records may be exported.</summary>
    public bool Exportable { get; init; } = true;

    /// <summary>Gets the fields of which at least one is needed.</summary>
    public IReadOnlyList<string> AtLeastOne { get; init; } = [];

    /// <summary>Gets the integrity checks that apply besides those of the field types.</summary>
    public IReadOnlyList<string> QualityChecks { get; init; } = [];

    /// <summary>Finds a field.</summary>
    /// <param name="name">The field name.</param>
    /// <returns>The field, or null.</returns>
    public BulkField? Field(string name) => Fields.FirstOrDefault(f => string.Equals(f.Name, name, StringComparison.Ordinal));
}
