// <copyright file="MobileSyncDelta.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Sync;

/// <summary>
/// The answer of the delta sync.
/// </summary>
/// <param name="Data">The records created or changed.</param>
/// <param name="Deleted">The identifiers of the records deleted.</param>
/// <param name="NextCursor">The cursor of the next page, when more records follow.</param>
/// <param name="ServerTime">The server time the read started at, ISO 8601; the app sends it back as "updated_since" next time.</param>
/// <param name="HasMore">Whether more records follow.</param>
public sealed record MobileSyncDelta(
    IReadOnlyList<IReadOnlyDictionary<string, object?>> Data,
    IReadOnlyList<Guid> Deleted,
    string? NextCursor,
    string ServerTime,
    bool HasMore);
