// <copyright file="ValidationIssueDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>One finding of the validation of an XBRL instance.</summary>
public sealed record ValidationIssueDto
{
    /// <summary>Gets error, warning or info.</summary>
    public string Severity { get; init; } = string.Empty;

    /// <summary>Gets the category.</summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the values of the message.</summary>
    public IReadOnlyDictionary<string, string> Params { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the message in the language of the dossier.</summary>
    public string Message { get; init; } = string.Empty;
}
