// <copyright file="BundleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>A merged dictionary, whole or as a delta.</summary>
/// <param name="Locale">The locale.</param>
/// <param name="VersionHash">The version hash.</param>
/// <param name="Mode">"full" or "delta".</param>
/// <param name="FullResyncRequired">Whether a delta request got the whole dictionary.</param>
/// <param name="Entries">The texts of a full answer.</param>
/// <param name="Delta">The changes of a delta answer.</param>
/// <param name="Metadata">The details of customised and protected texts.</param>
public sealed record BundleDto(
    string Locale,
    string VersionHash,
    string Mode,
    bool FullResyncRequired,
    IReadOnlyDictionary<string, string>? Entries,
    BundleDeltaDto? Delta,
    IReadOnlyDictionary<string, BundleMetadataDto>? Metadata)
{
    /// <summary>Gets the quoted ETag.</summary>
    public string Etag => $"\"{VersionHash}\"";

    /// <summary>Gets whether an "If-None-Match" header names this version.</summary>
    /// <param name="ifNoneMatch">The header.</param>
    /// <returns><see langword="true"/> when the client copy is current.</returns>
    public bool Matches(string? ifNoneMatch) =>
        ifNoneMatch?.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Any(t => string.Equals(t, "*", StringComparison.Ordinal)
                || string.Equals((t.StartsWith("W/", StringComparison.Ordinal) ? t[2..] : t).Trim('"'), VersionHash, StringComparison.Ordinal)) == true;
}
