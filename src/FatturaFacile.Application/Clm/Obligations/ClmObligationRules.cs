// <copyright file="ClmObligationRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Clm.Obligations;

/// <summary>
/// Small rules shared by the obligation handlers.
/// </summary>
public static class ClmObligationRules
{
    /// <summary>Longest closing note.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>Turns a blank recurrence rule into null and trims the others.</summary>
    /// <param name="rule">The rule as it was sent.</param>
    /// <returns>The rule to store, or null.</returns>
    public static string? NormalizeRule(string? rule) => string.IsNullOrWhiteSpace(rule) ? null : rule.Trim();
}
