// <copyright file="PlmDictionaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.Dictionary;

/// <summary>The labels and values of the PLM screens in one locale.</summary>
public sealed record PlmDictionaryDto
{
    /// <summary>Gets the locale.</summary>
    public string Locale { get; init; } = string.Empty;

    /// <summary>Gets the labels by key.</summary>
    public IReadOnlyDictionary<string, string> Translations { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the values.</summary>
    public PlmEnumsDto Enums { get; init; } = new();
}
