// <copyright file="MobileSyncBatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Sync;

/// <summary>
/// A page of records read for the delta sync.
/// </summary>
/// <param name="Rows">The records, oldest change first, at most the limit of the query.</param>
/// <param name="HasMore">Whether more records follow.</param>
public sealed record MobileSyncBatch(IReadOnlyList<MobileSyncRow> Rows, bool HasMore)
{
    /// <summary>Gets the page of an entity that has no records to sync.</summary>
    public static MobileSyncBatch Empty { get; } = new([], HasMore: false);
}
