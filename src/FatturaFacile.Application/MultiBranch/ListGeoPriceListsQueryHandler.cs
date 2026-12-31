// <copyright file="ListGeoPriceListsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="ListGeoPriceListsQuery"/>.</summary>
/// <param name="priceLists">The price lists.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="views">The price list views.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListGeoPriceListsQueryHandler(IRepository<GeographicRegionalPriceList> priceLists, IGridQuery gridQuery, GeoPriceListViews views, IMapper mapper)
    : IRequestHandler<ListGeoPriceListsQuery, GridResult<GeoPriceListDto>>
{
    private static readonly GridColumnMap<GeographicRegionalPriceList> Columns = new GridColumnMap<GeographicRegionalPriceList>()
        .Add("code", l => l.Code)
        .Add("name", l => l.Name)
        .Add("currency_code", l => l.CurrencyCode)
        .Add("priority", l => l.Priority)
        .Add("is_active", l => l.IsActive);

    /// <inheritdoc/>
    public Task<GridResult<GeoPriceListDto>> Handle(ListGeoPriceListsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<GeoPriceListDto>> HandleCoreAsync(ListGeoPriceListsQuery request, CancellationToken cancellationToken)
    {
        var query = priceLists.Query();
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
#pragma warning disable CA1304, CA1311, CA1862, MA0011, S1449 // Translated to SQL lower(): a StringComparison cannot be translated by either provider.
            var term = request.Search.Trim().ToLower();
            query = query.Where(l => l.Code.ToLower().Contains(term) || l.Name.ToLower().Contains(term));
#pragma warning restore CA1304, CA1311, CA1862, MA0011, S1449
        }

        if (request.IsActive is { } active)
        {
            query = query.Where(l => l.IsActive == active);
        }

        if (request.CurrencyCode is { } currency)
        {
            var code = currency.ToUpperInvariant();
            query = query.Where(l => l.CurrencyCode == code);
        }

        var result = await gridQuery.ExecuteAsync(
            query.OrderBy(l => l.Priority).ThenBy(l => l.Code),
            Columns,
            request.Grid,
            q => q.ProjectTo<GeoPriceListDto>(mapper.ConfigurationProvider),
            cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result;
        }

        var items = await views.WithOverrideCountsAsync(page.Items, cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<GeoPriceListDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
