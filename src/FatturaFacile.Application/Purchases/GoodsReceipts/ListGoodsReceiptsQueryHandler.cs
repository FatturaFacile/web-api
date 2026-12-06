// <copyright file="ListGoodsReceiptsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Purchases.GoodsReceipts;

/// <summary>
/// Handles <see cref="ListGoodsReceiptsQuery"/>: the rows carry no lines.
/// </summary>
/// <param name="receipts">The receipt repository.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListGoodsReceiptsQueryHandler(IRepository<GoodsReceipt> receipts, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListGoodsReceiptsQuery, GridResult<GoodsReceiptDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<GoodsReceiptDto>> Handle(ListGoodsReceiptsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return gridQuery.ExecuteAsync(
            receipts.Query().OrderByDescending(r => r.Date).ThenByDescending(r => r.CreatedAt).ThenBy(r => r.Id),
            GoodsReceiptListing.Columns,
            request.Grid,
            rows => rows.ProjectTo<GoodsReceiptDto>(mapper.ConfigurationProvider),
            cancellationToken);
    }
}
