// <copyright file="IntercompanyStatementSectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// A section of a consolidated statement.
/// </summary>
public sealed record IntercompanyStatementSectionDto
{
    /// <summary>Gets the section.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the translation key of the label.</summary>
    public string LabelKey { get; init; } = string.Empty;

    /// <summary>Gets the accounts.</summary>
    public IReadOnlyList<IntercompanyStatementLineDto> Lines { get; init; } = [];

    /// <summary>Gets the consolidated total.</summary>
    public string Total { get; init; } = string.Empty;

    /// <summary>Gets the total of the entities.</summary>
    public string TotalStandalone { get; init; } = string.Empty;

    /// <summary>Gets the total of the eliminations.</summary>
    public string TotalEliminations { get; init; } = string.Empty;
}
