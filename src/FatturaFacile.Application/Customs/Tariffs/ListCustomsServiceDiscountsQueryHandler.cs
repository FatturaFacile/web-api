// <copyright file="ListCustomsServiceDiscountsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Tariffs;

/// <summary>Handles <see cref="ListCustomsServiceDiscountsQuery"/>.</summary>
/// <param name="discounts">The discounts.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCustomsServiceDiscountsQueryHandler(IRepository<CustomsServiceDiscount> discounts, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListCustomsServiceDiscountsQuery, GridResult<CustomsServiceDiscountDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CustomsServiceDiscountDto>> Handle(ListCustomsServiceDiscountsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CustomsServiceDiscountDto>> HandleCoreAsync(ListCustomsServiceDiscountsQuery request, CancellationToken cancellationToken)
    {
        var ordered = discounts.Query().OrderBy(d => d.CreatedAt).ThenBy(d => d.Id);
        var page = await gridQuery.ExecuteAsync(ordered, CustomsListings.ServiceDiscounts, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(mapper.Map<CustomsServiceDiscountDto>);
    }
}
