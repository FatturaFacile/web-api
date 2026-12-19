// <copyright file="RosterTemplateRefDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>The shift template as shown on a shift.</summary>
public sealed record RosterTemplateRefDto
{
    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name per language.</summary>
    public IReadOnlyDictionary<string, string> Name { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the display color.</summary>
    public string ColorHex { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the shift is an on-call duty.</summary>
    public bool IsOnCall { get; init; }
}
