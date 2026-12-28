// <copyright file="CancelGiftCardCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="CancelGiftCardCommand"/>.</summary>
/// <param name="cards">The cards.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelGiftCardCommandHandler(
    IRepository<RetailGiftCard> cards,
    GiftCardLedger ledger,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<CancelGiftCardCommand, GiftCardDto>
{
    /// <inheritdoc/>
    public Task<GiftCardDto> Handle(CancelGiftCardCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GiftCardDto> HandleCoreAsync(CancelGiftCardCommand request, CancellationToken cancellationToken)
    {
        var card = await cards.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(RetailGiftCard), request.Id);
        if (!string.Equals(card.Status, RetailGiftCardStatuses.Cancelled, StringComparison.Ordinal))
        {
            card.Status = RetailGiftCardStatuses.Cancelled;
            await ledger.RecordAsync(card, "adjust", 0m, posSaleId: null, "cancelled", cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return mapper.Map<GiftCardDto>(card);
    }
}
