// <copyright file="BulkMergeInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The request of a merge.</summary>
public sealed record BulkMergeInput
{
    /// <summary>Gets the key of the entity.</summary>
    public string? Entity { get; init; }

    /// <summary>Gets the record that stays.</summary>
    public string? SurvivorId { get; init; }

    /// <summary>Gets the records merged into it.</summary>
    public IReadOnlyList<string>? DuplicateIds { get; init; }

    /// <summary>Gets the record whose value wins, by field.</summary>
    public IReadOnlyDictionary<string, string>? FieldChoices { get; init; }

    /// <summary>Gets a value indicating whether only to report what the merge would do.</summary>
    public bool DryRun { get; init; }
}
