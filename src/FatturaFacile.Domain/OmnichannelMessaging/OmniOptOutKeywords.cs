// <copyright file="OmniOptOutKeywords.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>Recognises a text that asks to stop receiving messages.</summary>
public static class OmniOptOutKeywords
{
    private static readonly string[] Always = ["STOP", "STOPP", "ARRET", "UNSUBSCRIBE", "ANNULLA", "DISISCRIVIMI", "ABMELDEN", "CANCELLAMI"];

    /// <summary>Whether the whole text is an opt-out keyword, ignoring case, accents on "ARRÊT" and punctuation.</summary>
    /// <param name="text">The received text.</param>
    /// <param name="accountKeywords">The keywords of the account.</param>
    /// <returns>True for an opt-out.</returns>
    public static bool Matches(string? text, IReadOnlyList<string> accountKeywords)
    {
        ArgumentNullException.ThrowIfNull(accountKeywords);
        var word = Normalize(text);
        return word.Length > 0
            && (Always.Contains(word, StringComparer.Ordinal) || accountKeywords.Any(k => string.Equals(Normalize(k), word, StringComparison.Ordinal)));
    }

    private static string Normalize(string? text) =>
        string.Concat((text ?? string.Empty).Where(char.IsLetterOrDigit)).ToUpperInvariant().Replace('Ê', 'E');
}
