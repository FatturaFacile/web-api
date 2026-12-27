// <copyright file="CollabTagDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Collaboration;

/// <summary>A shared tag.</summary>
public sealed record CollabTagDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the colour.</summary>
    public string? Color { get; init; }

    /// <summary>Gets how many records carry the tag; only the tag list counts them.</summary>
    public int? UsageCount { get; init; }

    /// <summary>Gets when the tag was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
