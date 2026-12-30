// <copyright file="CollabTagColor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Collaboration;

/// <summary>The accepted colours of a tag.</summary>
public static partial class CollabTagColor
{
    private const int TimeoutMilliseconds = 1000;

    [GeneratedRegex("^#[0-9a-fA-F]{6}$", RegexOptions.None, TimeoutMilliseconds)]
    private static partial Regex Pattern { get; }

    /// <summary>Tells whether a colour is "#rrggbb" or empty.</summary>
    /// <param name="color">The colour.</param>
    /// <returns>True when it is accepted.</returns>
    public static bool IsValid(string? color) => string.IsNullOrWhiteSpace(color) || Pattern.IsMatch(color.Trim());
}
