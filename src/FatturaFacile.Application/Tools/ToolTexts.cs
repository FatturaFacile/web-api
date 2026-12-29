// <copyright file="ToolTexts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.Tools;

/// <summary>The translated labels of the printed calculations and documents.</summary>
/// <param name="translator">The translator.</param>
public sealed class ToolTexts(ITranslator translator)
{
    /// <summary>Gets a label in the language of the request.</summary>
    /// <param name="key">The key, "TOOLS.&lt;TOOL&gt;.&lt;NAME&gt;".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The text ready to print; the key when it is not seeded.</returns>
    public async Task<string> GetAsync(string key, CancellationToken cancellationToken) =>
        ToolPdfText.Clean(await translator.TranslateAsync(key, locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? key);

    /// <summary>Gets a label in the language of a document.</summary>
    /// <param name="key">The key.</param>
    /// <param name="locale">The locale of the document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The text as seeded, line breaks included; the key when it is not seeded.</returns>
    public async Task<string> GetAsync(string key, LocaleCode locale, CancellationToken cancellationToken) =>
        await translator.TranslateAsync(key, locale, parameters: null, cancellationToken).ConfigureAwait(false) ?? key;
}
