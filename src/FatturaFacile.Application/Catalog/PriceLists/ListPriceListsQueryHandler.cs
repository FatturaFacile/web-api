// <copyright file="ListPriceListsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Catalog.PriceLists;

/// <summary>
/// Handles <see cref="ListPriceListsQuery"/>.
/// </summary>
/// <param name="priceLists">The price list repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPriceListsQueryHandler(IRepository<PriceList> priceLists, IQueryExecutor executor, IMapper mapper)
    : IRequestHandler<ListPriceListsQuery, IReadOnlyList<PriceListDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PriceListDto>> Handle(ListPriceListsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<PriceListDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var query = priceLists.Query().OrderByDescending(l => l.Priority).ThenBy(l => l.Name);
        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(mapper.Map<PriceListDto>)];
    }
}
