// <copyright file="LookupPosGiftCardCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="LookupPosGiftCardCommand"/>. The platform keeps no gift card ledger, so no card is known.</summary>
public sealed class LookupPosGiftCardCommandHandler : IRequestHandler<LookupPosGiftCardCommand, PosGiftCardDto>
{
    /// <inheritdoc/>
    public Task<PosGiftCardDto> Handle(LookupPosGiftCardCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromException<PosGiftCardDto>(new EntityNotFoundException(
            "pos_gift_card_not_found",
            "Unknown gift card.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = request.Code }));
    }
}
