// <copyright file="GetPriceListQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Catalog.PriceLists;

/// <summary>
/// Handles <see cref="GetPriceListQuery"/>.
/// </summary>
/// <param name="priceLists">The price list repository.</param>
/// <param name="items">The item repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetPriceListQueryHandler(IRepository<PriceList> priceLists, IRepository<PriceListItem> items, IMapper mapper)
    : IRequestHandler<GetPriceListQuery, PriceListDto>
{
    /// <inheritdoc/>
    public Task<PriceListDto> Handle(GetPriceListQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<PriceListDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var priceList = await priceLists.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PriceList), id);
        var children = await items.ListAsync(i => i.PriceListId == id, cancellationToken).ConfigureAwait(false);
        return PriceListProjection.Assemble(mapper, priceList, children);
    }
}
