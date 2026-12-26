// <copyright file="BulkReviewStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BulkOperations;

/// <summary>The states of a duplicate review.</summary>
public static class BulkReviewStatuses
{
    /// <summary>Waiting for a decision.</summary>
    public const string Pending = "pending";

    /// <summary>Merged into the existing record.</summary>
    public const string Merged = "merged";

    /// <summary>Kept as a second record.</summary>
    public const string Kept = "kept";

    /// <summary>Dropped.</summary>
    public const string Dismissed = "dismissed";
}
