// <copyright file="ToolEmails.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Tools;

/// <summary>The shape of an e-mail address the tools accept.</summary>
public static partial class ToolEmails
{
    [GeneratedRegex(@"^[^\s@]+@[^\s@]+\.[^\s@]+\z", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Pattern { get; }

    /// <summary>Tells whether a text looks like an e-mail address.</summary>
    /// <param name="value">The text.</param>
    /// <returns>Whether it has one "@" and a domain with a dot.</returns>
    public static bool IsValid(string? value) => value is not null && Pattern.IsMatch(value);
}
