// <copyright file="ListSpecialPricesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Pricing.SpecialPrices;

/// <summary>
/// Handles <see cref="ListSpecialPricesQuery"/> (Laravel "PricingCrudController::index"): the special prices of the tenant,
/// newest first.
/// </summary>
/// <param name="prices">The special prices.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListSpecialPricesQueryHandler(
    IRepository<CustomerSpecialPrice> prices,
    IGridQuery gridQuery) : IRequestHandler<ListSpecialPricesQuery, GridResult<CustomerSpecialPriceDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CustomerSpecialPriceDto>> Handle(ListSpecialPricesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CustomerSpecialPriceDto>> HandleCoreAsync(ListSpecialPricesQuery request, CancellationToken cancellationToken)
    {
        var source = prices.Query();
        if (request.CustomerId is { } customer)
        {
            source = source.Where(p => p.CustomerId == customer);
        }

        if (request.ProductId is { } product)
        {
            source = source.Where(p => p.ProductId == product);
        }

        if (!string.IsNullOrWhiteSpace(request.Currency))
        {
            var currency = request.Currency;
            source = source.Where(p => p.Currency == currency);
        }

        var result = await gridQuery.ExecuteAsync(source.OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id), SpecialPriceGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<CustomerSpecialPriceDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<CustomerSpecialPriceDto>([.. page.Items.Select(SpecialPricePresenter.Present)], page.Total, page.CurrentPage, page.PerPage));
    }
}
