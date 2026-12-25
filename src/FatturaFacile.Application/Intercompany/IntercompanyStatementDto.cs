// <copyright file="IntercompanyStatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// A consolidated balance sheet or income statement.
/// </summary>
public sealed record IntercompanyStatementDto
{
    /// <summary>Gets the sections.</summary>
    public IReadOnlyList<IntercompanyStatementSectionDto> Sections { get; init; } = [];

    /// <summary>Gets the totals by code.</summary>
    public IReadOnlyDictionary<string, string> Totals { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);
}
