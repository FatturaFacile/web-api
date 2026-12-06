// <copyright file="GetLedgerSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Settings;

/// <summary>
/// Handles <see cref="GetLedgerSettingsQuery"/> (Laravel "LedgerSettingsController@show").
/// </summary>
/// <param name="composer">The settings composer.</param>
public sealed class GetLedgerSettingsQueryHandler(LedgerSettingsComposer composer) : IRequestHandler<GetLedgerSettingsQuery, LedgerSettingsDto>
{
    /// <inheritdoc/>
    public Task<LedgerSettingsDto> Handle(GetLedgerSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return composer.ComposeAsync(cancellationToken);
    }
}
