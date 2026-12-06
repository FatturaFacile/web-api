// <copyright file="ListPurchaseRequestsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Purchases.Requests;

/// <summary>
/// Handles <see cref="ListPurchaseRequestsQuery"/>.
/// </summary>
/// <param name="requests">The request repository.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPurchaseRequestsQueryHandler(IRepository<PurchaseRequest> requests, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListPurchaseRequestsQuery, GridResult<PurchaseRequestDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PurchaseRequestDto>> Handle(ListPurchaseRequestsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return gridQuery.ExecuteAsync(
            requests.Query().OrderByDescending(r => r.RequestedDate).ThenByDescending(r => r.CreatedAt).ThenBy(r => r.Id),
            PurchaseRequestListing.Columns,
            request.Grid,
            rows => rows.ProjectTo<PurchaseRequestDto>(mapper.ConfigurationProvider),
            cancellationToken);
    }
}
