// <copyright file="TranslationKeys.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The format of a translation key, "group.key".</summary>
public static partial class TranslationKeys
{
    /// <summary>The longest text of a translation.</summary>
    public const int ValueMaxLength = 5000;

    [GeneratedRegex(@"^[A-Za-z0-9_\-]{1,100}(\.[A-Za-z0-9_\-]+)+$", RegexOptions.ExplicitCapture | RegexOptions.NonBacktracking)]
    private static partial Regex Pattern { get; }

    /// <summary>Gets whether a key is well formed.</summary>
    /// <param name="key">The key.</param>
    /// <returns><see langword="true"/> when well formed.</returns>
    public static bool IsValid(string? key) => key is { Length: <= 255 } && Pattern.IsMatch(key);
}
