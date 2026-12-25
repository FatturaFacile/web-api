// <copyright file="ReclassificationWarningDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>A warning of the generation of the statements.</summary>
public sealed record ReclassificationWarningDto
{
    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets info or warning.</summary>
    public string Severity { get; init; } = "info";

    /// <summary>Gets the parameters.</summary>
    public IReadOnlyDictionary<string, string> Params { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the translated text.</summary>
    public string? Message { get; init; }
}
