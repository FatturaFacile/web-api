// <copyright file="OutboxTranslation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FluentValidation;
using FluentValidation.Results;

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

    /// <summary>Adds a localized failure that also names its translation key.</summary>
    /// <typeparam name="T">The validated request.</typeparam>
    /// <param name="context">The validation in progress.</param>
    /// <param name="field">The invalid field.</param>
    /// <param name="translator">The translator.</param>
    /// <param name="key">The key.</param>
    /// <param name="fallback">The English text used when no locale has the key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the failure is added.</returns>
    public static Task AddKeyedFailureAsync<T>(this ValidationContext<T> context, string field, ITranslator translator, string key, string fallback, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(translator);
        return AddKeyedFailureCoreAsync(context, field, translator, key, fallback, cancellationToken);
    }

    private static async Task AddKeyedFailureCoreAsync<T>(ValidationContext<T> context, string field, ITranslator translator, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await MessageCoreAsync(translator, key, fallback, cancellationToken).ConfigureAwait(false);
        context.AddFailure(new ValidationFailure(field, message) { CustomState = new ValidationMessageKey(key) });
    }

    private static async Task<string> MessageCoreAsync(ITranslator translator, string key, string fallback, CancellationToken cancellationToken) =>
        await translator.TranslateAsync(key, locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? fallback;
}
