// <copyright file="NoticeFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>The filters of the list of notices; they arrive as query-string text and are checked by the validator.</summary>
public sealed record NoticeFilters
{
    /// <summary>Gets the customer.</summary>
    public Optional<string?> CustomerId { get; init; }

    /// <summary>Gets the status.</summary>
    public Optional<string?> Status { get; init; }

    /// <summary>Gets the dunning level, 0 to 3.</summary>
    public Optional<string?> Level { get; init; }

    /// <summary>Gets the kind.</summary>
    public Optional<string?> Kind { get; init; }

    /// <summary>Gets the batch.</summary>
    public Optional<string?> BatchId { get; init; }
}
