// <copyright file="MailTexts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ValueObjects;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.Mail;

/// <summary>The seeded texts and the web links of the messages (translation group "mail").</summary>
/// <param name="translator">The translator.</param>
/// <param name="options">The mail settings.</param>
public sealed class MailTexts(ITranslator translator, IOptions<MailOptions> options)
{
    /// <summary>Gets a text, falling back to the given English one.</summary>
    /// <param name="key">The key inside the group "mail".</param>
    /// <param name="fallback">The English text, with the same ":name" placeholders.</param>
    /// <param name="locale">The requested locale, or null for the locale of the request.</param>
    /// <param name="values">The placeholder values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the text.</returns>
    public Task<string> GetAsync(string key, string fallback, string? locale, IReadOnlyDictionary<string, object?>? values, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(fallback);
        return GetCoreAsync(key, fallback, locale, values, cancellationToken);
    }

    /// <summary>Gets the address of a page of the web application.</summary>
    /// <param name="path">The path with its query, starting with "/".</param>
    /// <returns>The absolute address.</returns>
    public string Link(string path) => (options.Value.FrontendUrl ?? string.Empty).TrimEnd('/') + path;

    private async Task<string> GetCoreAsync(string key, string fallback, string? locale, IReadOnlyDictionary<string, object?>? values, CancellationToken cancellationToken)
    {
        var text = await translator.TranslateAsync("mail." + key, LocaleCode.ResolveBestMatch(locale), values, cancellationToken).ConfigureAwait(false);
        return text ?? (values ?? new Dictionary<string, object?>(StringComparer.Ordinal))
            .OrderByDescending(p => p.Key.Length)
            .Aggregate(fallback, (current, pair) => current.Replace(":" + pair.Key, Convert.ToString(pair.Value, CultureInfo.InvariantCulture), StringComparison.Ordinal));
    }
}
