// <copyright file="AdrWarningDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DangerousGoods.Calculation;

/// <summary>A warning of an ADR evaluation.</summary>
/// <param name="Code">The code, the suffix of the "ADR.WARN." translation.</param>
/// <param name="Severity">The severity, "error" or "warning".</param>
/// <param name="Context">The values of the text.</param>
public sealed record AdrWarningDto(string Code, string Severity, IReadOnlyDictionary<string, object?> Context)
{
    /// <summary>Gets the translated text.</summary>
    public string Text { get; init; } = string.Empty;
}
