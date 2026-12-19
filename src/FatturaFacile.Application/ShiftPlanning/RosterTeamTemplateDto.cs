// <copyright file="RosterTeamTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>The template of a colleague's shift as the team calendar shows it.</summary>
public sealed record RosterTeamTemplateDto
{
    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name per language.</summary>
    public IReadOnlyDictionary<string, string> Name { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the display color.</summary>
    public string ColorHex { get; init; } = string.Empty;
}
