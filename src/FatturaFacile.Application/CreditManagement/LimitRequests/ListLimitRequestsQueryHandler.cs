// <copyright file="ListLimitRequestsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.CreditManagement.Scoring;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.LimitRequests;

/// <summary>Handles <see cref="ListLimitRequestsQuery"/>.</summary>
/// <param name="requests">The requests.</param>
/// <param name="source">The customer reader.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListLimitRequestsQueryHandler(IRepository<CreditLimitRequest> requests, CustomerScoringSource source, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListLimitRequestsQuery, GridResult<LimitRequestDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<LimitRequestDto>> Handle(ListLimitRequestsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<LimitRequestDto>> HandleCoreAsync(ListLimitRequestsQuery request, CancellationToken cancellationToken)
    {
        var query = requests.Query();
        if (Guid.TryParse(request.CustomerId, out var customer))
        {
            query = query.Where(r => r.CustomerId == customer);
        }

        if (request.Status is { Length: > 0 } status)
        {
            query = query.Where(r => r.Status == status);
        }

        var ordered = query.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id);
        var result = await gridQuery.ExecuteAsync(ordered, LimitRequestGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<LimitRequestDto>(values);
        }

        var page = result.Page!;
        var items = mapper.Map<List<LimitRequestDto>>(page.Items);
        var names = await source.NamesAsync([.. items.Select(i => i.CustomerId)], cancellationToken).ConfigureAwait(false);
        var named = items.ConvertAll(i => i with { CustomerName = names.GetValueOrDefault(i.CustomerId) });
        return GridResult.FromPage(new GridPagedResult<LimitRequestDto>(named, page.Total, page.CurrentPage, page.PerPage));
    }
}
