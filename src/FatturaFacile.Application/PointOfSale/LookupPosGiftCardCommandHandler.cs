// <copyright file="LookupPosGiftCardCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FiscalRetail;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="LookupPosGiftCardCommand"/> from the gift card ledger.</summary>
/// <param name="ledger">The ledger.</param>
public sealed class LookupPosGiftCardCommandHandler(GiftCardLedger ledger) : IRequestHandler<LookupPosGiftCardCommand, PosGiftCardDto>
{
    /// <inheritdoc/>
    public Task<PosGiftCardDto> Handle(LookupPosGiftCardCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PosGiftCardDto> HandleCoreAsync(LookupPosGiftCardCommand request, CancellationToken cancellationToken)
    {
        var card = await ledger.FindAsync(request.Code, cancellationToken).ConfigureAwait(false);
        DateOnly? expires = card.ExpiresAt is { } at ? DateOnly.FromDateTime(at) : null;
        return new PosGiftCardDto(card.Code, card.Balance, card.Currency, card.Status, expires);
    }
}
