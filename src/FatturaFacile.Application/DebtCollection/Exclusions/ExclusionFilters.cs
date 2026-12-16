// <copyright file="ExclusionFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Exclusions;

/// <summary>The filters of the list of exclusions; they arrive as query-string text and are checked by the validator.</summary>
public sealed record ExclusionFilters
{
    /// <summary>Gets the customer.</summary>
    public Optional<string?> CustomerId { get; init; }

    /// <summary>Gets the flag that keeps only the exclusions still in force.</summary>
    public Optional<string?> Active { get; init; }
}
