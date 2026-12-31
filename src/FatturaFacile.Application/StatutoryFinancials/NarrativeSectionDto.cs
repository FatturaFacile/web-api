// <copyright file="NarrativeSectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>A narrative section of the notes.</summary>
public sealed record NarrativeSectionDto
{
    /// <summary>Gets the key.</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the text.</summary>
    public string Body { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether a user changed it.</summary>
    public bool Edited { get; init; }
}
