// <copyright file="GetCustomFieldDictionaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ValueObjects;
using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Handles <see cref="GetCustomFieldDictionaryQuery"/>.</summary>
/// <param name="translator">The translator.</param>
public sealed class GetCustomFieldDictionaryQueryHandler(ITranslator translator) : IRequestHandler<GetCustomFieldDictionaryQuery, CustomFieldDictionaryDto>
{
    /// <inheritdoc/>
    public Task<CustomFieldDictionaryDto> Handle(GetCustomFieldDictionaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<CustomFieldDictionaryDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var locale = LocaleCode.ResolveBestMatch(CultureInfo.CurrentUICulture.Name) ?? LocaleCode.English;
        var texts = await translator.GetBundleAsync(locale, "CUSTOM_FIELDS", cancellationToken).ConfigureAwait(false);
        return new CustomFieldDictionaryDto(locale.Language, texts, CustomFieldCatalogs.Build());
    }
}
