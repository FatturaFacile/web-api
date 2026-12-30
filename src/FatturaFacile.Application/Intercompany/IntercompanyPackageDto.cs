// <copyright file="IntercompanyPackageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// A consolidated financial statement package.
/// </summary>
public sealed record IntercompanyPackageDto
{
    /// <summary>Gets the package.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the run.</summary>
    public Guid RunId { get; init; }

    /// <summary>Gets the standard.</summary>
    public string Standard { get; init; } = string.Empty;

    /// <summary>Gets the SHA-256 of the payload.</summary>
    public string Checksum { get; init; } = string.Empty;

    /// <summary>Gets when it was generated.</summary>
    public string GeneratedAt { get; init; } = string.Empty;

    /// <summary>Gets the sections of the payload.</summary>
    public IReadOnlyList<string> Sections { get; init; } = [];

    /// <summary>Gets the payload, only when one package is read.</summary>
    public JsonElement? Payload { get; init; }
}
