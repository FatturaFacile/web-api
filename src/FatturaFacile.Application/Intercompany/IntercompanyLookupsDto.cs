// <copyright file="IntercompanyLookupsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The codes of the module.
/// </summary>
public sealed record IntercompanyLookupsDto
{
    /// <summary>Gets the codes of each enumeration.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> Enums { get; init; } = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);

    /// <summary>Gets the accounting standards.</summary>
    public IReadOnlyList<IntercompanyStandardDto> Standards { get; init; } = [];
}
