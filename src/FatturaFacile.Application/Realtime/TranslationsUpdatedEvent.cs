// <copyright file="TranslationsUpdatedEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Realtime;

/// <summary>
/// Payload of <see cref="RealtimeEventNames.TranslationsUpdated"/>.
/// </summary>
/// <param name="LocaleCodes">The locales whose dictionaries changed.</param>
/// <param name="UpdatedKeys">The changed translation keys (possibly truncated).</param>
/// <param name="Truncated">Whether <paramref name="UpdatedKeys"/> is incomplete and the dictionaries must be refetched.</param>
/// <param name="NewETag">The new bundle ETag, if known.</param>
/// <param name="VersionHash">The new bundle version hash, if known.</param>
/// <param name="ETags">The new ETag of each changed locale.</param>
/// <param name="VersionHashes">The new version hash of each changed locale.</param>
public sealed record TranslationsUpdatedEvent(
    IReadOnlyList<string> LocaleCodes,
    IReadOnlyList<string> UpdatedKeys,
    bool Truncated = false,
    string? NewETag = null,
    string? VersionHash = null,
    IReadOnlyDictionary<string, string>? ETags = null,
    IReadOnlyDictionary<string, string>? VersionHashes = null);
