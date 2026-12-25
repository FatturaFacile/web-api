// <copyright file="MatrixRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>An account of the worksheet.</summary>
public sealed record MatrixRowDto
{
    /// <summary>Gets the group account.</summary>
    public string AccountCode { get; init; } = string.Empty;

    /// <summary>Gets the name in the language of the request.</summary>
    public string AccountName { get; init; } = string.Empty;

    /// <summary>Gets the translation key.</summary>
    public string? LabelKey { get; init; }

    /// <summary>Gets the nature.</summary>
    public string Nature { get; init; } = string.Empty;

    /// <summary>Gets the statement section.</summary>
    public string Section { get; init; } = string.Empty;

    /// <summary>Gets the amounts by column key.</summary>
    public IReadOnlyDictionary<string, string> Cells { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);
}
