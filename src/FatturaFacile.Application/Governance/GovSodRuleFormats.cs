// <copyright file="GovSodRuleFormats.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.Governance;

namespace FatturaFacile.Application.Governance;

/// <summary>The formats of rule codes and duties.</summary>
public static partial class GovSodRuleFormats
{
    /// <summary>Gets the format of a code: capitals, digits and dashes.</summary>
    [GeneratedRegex("^[A-Z0-9-]+\\z", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 500)]
    public static partial Regex Code { get; }

    [GeneratedRegex("^[a-zA-Z0-9_.*:-]+\\z", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 500)]
    private static partial Regex Duty { get; }

    /// <summary>Tells whether a text names a duty.</summary>
    /// <param name="value">The text.</param>
    /// <returns>True for a duty of at most 120 characters.</returns>
    public static bool IsDuty(string? value) => value is { Length: > 0 and <= GovSodRule.DutyMaxLength } && Duty.IsMatch(value);
}
