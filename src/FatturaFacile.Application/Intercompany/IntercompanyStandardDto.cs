// <copyright file="IntercompanyStandardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// An accounting standard of the statements.
/// </summary>
public sealed record IntercompanyStandardDto
{
    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the translation key of the name.</summary>
    public string NameKey { get; init; } = string.Empty;

    /// <summary>Gets the framework.</summary>
    public string Framework { get; init; } = string.Empty;
}
