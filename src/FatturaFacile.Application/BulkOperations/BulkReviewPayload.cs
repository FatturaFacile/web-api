// <copyright file="BulkReviewPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The parsed values of a parked row.</summary>
public sealed record BulkReviewPayload
{
    /// <summary>Gets the values of the mapped fields by column.</summary>
    public IReadOnlyDictionary<string, string?> Attributes { get; init; } = new Dictionary<string, string?>(StringComparer.Ordinal);

    /// <summary>Gets the defaults of a new record by column.</summary>
    public IReadOnlyDictionary<string, string> Defaults { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);
}
