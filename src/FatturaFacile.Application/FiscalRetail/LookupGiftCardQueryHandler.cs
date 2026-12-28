// <copyright file="LookupGiftCardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="LookupGiftCardQuery"/>.</summary>
/// <param name="ledger">The ledger.</param>
/// <param name="mapper">The mapper.</param>
public sealed class LookupGiftCardQueryHandler(
    GiftCardLedger ledger,
    IMapper mapper) : IRequestHandler<LookupGiftCardQuery, GiftCardDto>
{
    /// <inheritdoc/>
    public Task<GiftCardDto> Handle(LookupGiftCardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Code, cancellationToken);
    }

    private async Task<GiftCardDto> HandleCoreAsync(string code, CancellationToken cancellationToken)
    {
        var card = await ledger.FindAsync(code, cancellationToken).ConfigureAwait(false);
        return mapper.Map<GiftCardDto>(card);
    }
}
