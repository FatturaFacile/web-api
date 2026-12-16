// <copyright file="GetCurrencySettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Currencies.Settings;

/// <summary>Handles <see cref="GetCurrencySettingsQuery"/>.</summary>
/// <param name="reader">The settings reader.</param>
public sealed class GetCurrencySettingsQueryHandler(CurrencySettingsReader reader) : IRequestHandler<GetCurrencySettingsQuery, CurrencySettingsDto>
{
    /// <inheritdoc/>
    public Task<CurrencySettingsDto> Handle(GetCurrencySettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<CurrencySettingsDto> HandleCoreAsync(CancellationToken cancellationToken) =>
        CurrencySettingsDto.From(await reader.EffectiveAsync(cancellationToken).ConfigureAwait(false));
}
