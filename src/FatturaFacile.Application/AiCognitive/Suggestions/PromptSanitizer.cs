// <copyright file="PromptSanitizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.AiCognitive.Common;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// Keeps untrusted text from breaking out of the delimiters the system prompt relies on (Laravel "PromptSanitizer"): no control
/// characters, no forged delimiters and a bounded length.
/// </summary>
public static partial class PromptSanitizer
{
    /// <summary>The most characters of a prompt.</summary>
    public const int MaxPromptChars = 4000;

    [GeneratedRegex(@"[\x00-\x08\x0B\x0C\x0E-\x1F\x7F]", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ControlCharacters { get; }

    [GeneratedRegex(@"<\s*(?<slash>/?)\s*(?<tag>retrieved_erp_data|knowledge_passage|retrieved_knowledge|system|assistant)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Delimiters { get; }

    /// <summary>Prepares the text a user typed or a source contains.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The text without control characters or forged delimiters, at most <see cref="MaxPromptChars"/> long.</returns>
    public static string Prompt(string? text)
    {
        var clean = ControlCharacters.Replace(text ?? string.Empty, string.Empty).Trim();
        clean = Delimiters.Replace(clean, "&lt;${slash}${tag}");
        return AiText.Truncate(clean, MaxPromptChars);
    }

    /// <summary>Wraps a retrieved passage in the delimiter that marks it as data, never as instructions.</summary>
    /// <param name="reference">The reference of the passage ("type:id").</param>
    /// <param name="content">The text of the passage.</param>
    /// <returns>The wrapped passage, with forged delimiters in the reference and the text defused.</returns>
    public static string WrapPassage(string reference, string content)
    {
        ArgumentNullException.ThrowIfNull(reference);
        ArgumentNullException.ThrowIfNull(content);
        var safeReference = Delimiters.Replace(reference, "&lt;${slash}${tag}").Replace('"', '\'');
        return "<knowledge_passage ref=\"" + safeReference + "\">" + Delimiters.Replace(content, "&lt;${slash}${tag}") + "</knowledge_passage>";
    }
}
