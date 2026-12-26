// <copyright file="BulkSelectionInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Which records an export or a bulk update takes.</summary>
public record BulkSelectionInput
{
    /// <summary>Gets the key of the entity.</summary>
    public string? Entity { get; init; }

    /// <summary>Gets the explicit records.</summary>
    public IReadOnlyList<string>? Ids { get; init; }

    /// <summary>Gets the exact-match filters by field.</summary>
    public IReadOnlyDictionary<string, JsonElement>? Filters { get; init; }

    /// <summary>Gets the free text search.</summary>
    public string? Search { get; init; }
}
