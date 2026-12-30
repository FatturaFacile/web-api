// <copyright file="ListGiftCardsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="ListGiftCardsQuery"/>.</summary>
/// <param name="cards">The cards.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListGiftCardsQueryHandler(
    IRepository<RetailGiftCard> cards,
    IGridQuery gridQuery,
    IMapper mapper) : IRequestHandler<ListGiftCardsQuery, GridResult<GiftCardDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<GiftCardDto>> Handle(ListGiftCardsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<GiftCardDto>> HandleCoreAsync(ListGiftCardsQuery request, CancellationToken cancellationToken)
    {
        var source = cards.Query();
        if (request.Status is { } status)
        {
            source = source.Where(c => c.Status == status);
        }

        if (request.Type is { } type)
        {
            source = source.Where(c => c.Type == type);
        }

        var ordered = source.OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id);
        var result = await gridQuery.ExecuteAsync(ordered, GiftCardListings.Cards, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<GiftCardDto>);
    }
}
