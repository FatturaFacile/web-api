// <copyright file="BiFailureText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The text shown for a widget or a snapshot that could not be calculated.</summary>
/// <param name="translator">The translator.</param>
public sealed class BiFailureText(ITranslator translator)
{
    /// <summary>The translated reason; the first field message of a validation failure.</summary>
    /// <param name="failure">The failure.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The text.</returns>
    public Task<string> ForAsync(DomainException failure, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failure);
        return ForCoreAsync(failure, cancellationToken);
    }

    private async Task<string> ForCoreAsync(DomainException failure, CancellationToken cancellationToken)
    {
        return failure is RequestValidationException { Errors.Count: > 0 } invalid
            ? invalid.Errors.OrderBy(e => e.Key, StringComparer.Ordinal).First().Value[0]
            : await translator.TranslateAsync("problems." + failure.Code, locale: null, parameters: null, cancellationToken).ConfigureAwait(false)
                ?? failure.Message;
    }
}
