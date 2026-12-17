// <copyright file="RevisionItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>The item of a revision.</summary>
public sealed record RevisionItemDto
{
    /// <summary>Gets the item.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string ItemCode { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;
}
