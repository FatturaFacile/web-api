// <copyright file="GetTranslationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ValueObjects;
using MediatR;

namespace FatturaFacile.Application.Translations;

/// <summary>
/// Handles <see cref="GetTranslationsQuery"/>.
/// </summary>
/// <param name="translator">The translator.</param>
public sealed class GetTranslationsQueryHandler(ITranslator translator) : IRequestHandler<GetTranslationsQuery, TranslationBundleDto>
{
    /// <inheritdoc/>
    public Task<TranslationBundleDto> Handle(GetTranslationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(LocaleCode.Parse(request.Locale), request.Group, cancellationToken);
    }

    private async Task<TranslationBundleDto> HandleCoreAsync(LocaleCode locale, string? group, CancellationToken cancellationToken)
    {
        var translations = await translator.GetBundleAsync(locale, group, cancellationToken).ConfigureAwait(false);
        return new TranslationBundleDto(locale.Value, group, translations);
    }
}
