// <copyright file="BulkTexts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The translated "BULK." texts.</summary>
/// <param name="translator">The translator.</param>
public sealed class BulkTexts(ITranslator translator)
{
    private static readonly string[] Locales = ["it-CH", "de-CH", "fr-CH", "en"];

    /// <summary>Builds a conflict; the text comes from "problems.bulk_{code}".</summary>
    /// <param name="code">The code.</param>
    /// <param name="count">An optional record count.</param>
    /// <returns>The exception.</returns>
    public static ConflictException Conflict(string code, int? count = null) => new(
        "bulk_" + code,
        "The bulk operation does not allow this.",
        count is { } value ? new Dictionary<string, object?>(StringComparer.Ordinal) { ["count"] = value.ToString(CultureInfo.InvariantCulture) } : null);

    /// <summary>Gets a text.</summary>
    /// <param name="key">The key after "BULK.".</param>
    /// <param name="locale">The locale; the request locale when null.</param>
    /// <param name="parameters">The placeholder values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The text, or the key.</returns>
    public async Task<string> TextAsync(string key, LocaleCode? locale, IReadOnlyDictionary<string, string>? parameters, CancellationToken cancellationToken)
    {
        var text = await translator.TranslateAsync("BULK." + key, locale, parameters: null, cancellationToken).ConfigureAwait(false) ?? ("BULK." + key);
        foreach (var (name, value) in parameters ?? new Dictionary<string, string>(StringComparer.Ordinal))
        {
            text = text.Replace("{" + name + "}", value, StringComparison.Ordinal);
        }

        return text;
    }

    /// <summary>Gets the text of an issue.</summary>
    /// <param name="code">The code.</param>
    /// <param name="parameters">The placeholder values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The text.</returns>
    public Task<string> IssueAsync(string code, IReadOnlyDictionary<string, string>? parameters, CancellationToken cancellationToken) =>
        TextAsync("ERR." + code, locale: null, parameters, cancellationToken);

    /// <summary>Gets the names a column of a field may carry: the field name and its labels.</summary>
    /// <param name="field">The field.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The names.</returns>
    public async Task<IReadOnlyList<string>> AliasesAsync(string field, CancellationToken cancellationToken)
    {
        var names = new List<string> { field };
        foreach (var locale in Locales)
        {
            if (await translator.TranslateAsync("BULK.FIELD." + field, LocaleCode.ResolveBestMatch(locale), parameters: null, cancellationToken).ConfigureAwait(false) is { } label)
            {
                names.Add(label);
            }
        }

        return names;
    }

    /// <summary>Builds a validation failure of one request field.</summary>
    /// <param name="field">The request field.</param>
    /// <param name="code">The issue code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="parameters">The placeholder values.</param>
    /// <returns>The exception.</returns>
    public async Task<RequestValidationException> RejectionAsync(string field, string code, CancellationToken cancellationToken, IReadOnlyDictionary<string, string>? parameters = null) =>
        new(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            [field] = [await IssueAsync(code, parameters, cancellationToken).ConfigureAwait(false)],
        });
}
