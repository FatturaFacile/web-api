// <copyright file="ListDiscountListsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Handles <see cref="ListDiscountListsQuery"/>.</summary>
/// <param name="lists">The lists.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="reader">The reader.</param>
public sealed class ListDiscountListsQueryHandler(IRepository<BillDiscountList> lists, IGridQuery gridQuery, DiscountListReader reader)
    : IRequestHandler<ListDiscountListsQuery, GridResult<DiscountListDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<DiscountListDto>> Handle(ListDiscountListsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<BillDiscountList> Filter(IQueryable<BillDiscountList> query, DiscountListFilters filters)
    {
        if (filters.ListType is { Length: > 0 } type)
        {
            query = query.Where(l => l.ListType == type);
        }

        if (filters.Status is { Length: > 0 } status)
        {
            query = query.Where(l => l.Status == status);
        }

        // A filter value that is not an identifier matches nothing.
        if (filters.BankAccountId is { Length: > 0 })
        {
            var bank = Guid.TryParse(filters.BankAccountId, out var id) ? id : Guid.Empty;
            query = query.Where(l => l.BankAccountId == bank);
        }

        return query;
    }

    private async Task<GridResult<DiscountListDto>> HandleCoreAsync(ListDiscountListsQuery request, CancellationToken cancellationToken)
    {
        var source = Filter(lists.Query().Where(l => !l.Discarded), request.Filters)
            .OrderByDescending(l => l.PresentationDate)
            .ThenByDescending(l => l.BatchNumber);
        var result = await gridQuery.ExecuteAsync(source, DiscountListGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<DiscountListDto>(values);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<DiscountListDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
