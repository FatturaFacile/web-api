// <copyright file="LocaleCode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Domain.ValueObjects;

/// <summary>
/// One of the locales supported by the backend-driven translations: "it-CH", "de-CH", "fr-CH", "en" and "it-IT".
/// </summary>
public sealed record LocaleCode
{
    private LocaleCode(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Gets the Swiss Italian locale, the default of the platform.
    /// </summary>
    public static LocaleCode ItalianSwitzerland { get; } = new("it-CH");

    /// <summary>
    /// Gets the Swiss German locale.
    /// </summary>
    public static LocaleCode GermanSwitzerland { get; } = new("de-CH");

    /// <summary>
    /// Gets the Swiss French locale.
    /// </summary>
    public static LocaleCode FrenchSwitzerland { get; } = new("fr-CH");

    /// <summary>
    /// Gets the English locale.
    /// </summary>
    public static LocaleCode English { get; } = new("en");

    /// <summary>
    /// Gets the Italian (Italy) locale.
    /// </summary>
    public static LocaleCode ItalianItaly { get; } = new("it-IT");

    /// <summary>
    /// Gets the default locale used when the request names none that is supported.
    /// </summary>
    public static LocaleCode Default => ItalianSwitzerland;

    /// <summary>
    /// Gets every supported locale, in fallback priority order.
    /// </summary>
    public static IReadOnlyList<LocaleCode> Supported { get; } =
        [ItalianSwitzerland, GermanSwitzerland, FrenchSwitzerland, English, ItalianItaly];

    /// <summary>
    /// Gets the canonical locale code, for example "it-CH".
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Gets the two-letter ISO 639-1 language of the locale, for example "it".
    /// </summary>
    public string Language => Value.Length > 2 ? Value[..2] : Value;

    /// <summary>
    /// Finds the supported locale that matches a code exactly (case-insensitive).
    /// </summary>
    /// <param name="value">The requested code.</param>
    /// <param name="locale">The matching locale, when found.</param>
    /// <returns><see langword="true"/> when the code is a supported locale.</returns>
    public static bool TryParse(string? value, out LocaleCode? locale)
    {
        locale = Supported.FirstOrDefault(l => string.Equals(l.Value, value?.Trim(), StringComparison.OrdinalIgnoreCase));
        return locale is not null;
    }

    /// <summary>
    /// Parses a supported locale code.
    /// </summary>
    /// <param name="value">The requested code.</param>
    /// <returns>The matching locale.</returns>
    /// <exception cref="BusinessRuleViolationException">The code is not a supported locale.</exception>
    public static LocaleCode Parse(string? value) =>
        TryParse(value, out var locale) && locale is not null
            ? locale
            : throw new BusinessRuleViolationException(
                "unsupported_locale",
                $"The locale '{value}' is not supported.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["locale"] = value });

    /// <summary>
    /// Resolves the best supported locale for a requested code: the exact locale, else the first supported locale with
    /// the same language (so "it" and "it-LI" resolve to "it-CH", "de-DE" to "de-CH"), else <see langword="null"/>.
    /// </summary>
    /// <param name="requested">The requested code, such as a header value.</param>
    /// <returns>The best match, or <see langword="null"/> when no supported locale shares the language.</returns>
    public static LocaleCode? ResolveBestMatch(string? requested)
    {
        if (string.IsNullOrWhiteSpace(requested))
        {
            return null;
        }

        if (TryParse(requested, out var exact))
        {
            return exact;
        }

        var trimmed = requested.Trim();
        var language = trimmed.Length >= 2 ? trimmed[..2] : trimmed;
        return Supported.FirstOrDefault(l => string.Equals(l.Language, language, StringComparison.OrdinalIgnoreCase));
    }

    /// <inheritdoc/>
    public override string ToString() => Value;
}
