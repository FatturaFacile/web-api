// <copyright file="OutboxTranslation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.Outbox;

/// <summary>Translation with an English fallback.</summary>
public static class OutboxTranslation
{
    /// <summary>Translates a key for the current culture.</summary>
    /// <param name="translator">The translator.</param>
    /// <param name="key">The key.</param>
    /// <param name="fallback">The English text used when no locale has the key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The message.</returns>
    public static Task<string> MessageAsync(this ITranslator translator, string key, string fallback, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(translator);
        return MessageCoreAsync(translator, key, fallback, cancellationToken);
    }

    private static async Task<string> MessageCoreAsync(ITranslator translator, string key, string fallback, CancellationToken cancellationToken) =>
        await translator.TranslateAsync(key, locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? fallback;
}
