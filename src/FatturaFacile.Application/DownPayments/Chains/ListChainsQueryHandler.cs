// <copyright file="ListChainsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DownPayments.Chains;

/// <summary>
/// Handles <see cref="ListChainsQuery"/>: the chains of the company, latest first.
/// </summary>
/// <param name="chains">The chains.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListChainsQueryHandler(IRepository<DownPaymentChain> chains, IGridQuery gridQuery)
    : IRequestHandler<ListChainsQuery, GridResult<ChainDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ChainDto>> Handle(ListChainsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<DownPaymentChain> Narrow(IQueryable<DownPaymentChain> source, ListChainsQuery request)
    {
        if (Guid.TryParse(request.CustomerId, out var customerId))
        {
            source = source.Where(c => c.CustomerId == customerId);
        }

        if (Guid.TryParse(request.SourceId, out var sourceId))
        {
            source = source.Where(c => c.SourceId == sourceId);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            source = source.Where(c => c.Status == status);
        }

        if (!string.IsNullOrEmpty(request.SourceType))
        {
            var type = request.SourceType;
            source = source.Where(c => c.SourceType == type);
        }

        if (!string.IsNullOrEmpty(request.Country))
        {
            var country = request.Country;
            source = source.Where(c => c.Jurisdiction == country);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var needle = request.Search.Trim();
            source = source.Where(c => c.ChainNumber.Contains(needle) || c.SourceNumber!.Contains(needle) || c.CustomerName!.Contains(needle));
        }

        return source;
    }

    private async Task<GridResult<ChainDto>> HandleCoreAsync(ListChainsQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(chains.Query(), request).OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id);
        var result = await gridQuery.ExecuteAsync(source, ChainGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<ChainDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<ChainDto>([.. page.Items.Select(ChainDto.From)], page.Total, page.CurrentPage, page.PerPage));
    }
}
