// <copyright file="StatementRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A row of a statement.</summary>
public sealed record StatementRowDto
{
    /// <summary>Gets the key of the row.</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Gets the translation key.</summary>
    public string? LabelKey { get; init; }

    /// <summary>Gets the text of a row without translation key.</summary>
    public string? Label { get; init; }

    /// <summary>Gets the group account.</summary>
    public string? AccountCode { get; init; }

    /// <summary>Gets the indentation level.</summary>
    public int Level { get; init; }

    /// <summary>Gets the kind: line, subtotal or total.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the amount.</summary>
    public string Amount { get; init; } = string.Empty;
}
