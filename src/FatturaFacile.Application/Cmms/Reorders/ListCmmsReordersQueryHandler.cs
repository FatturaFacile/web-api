// <copyright file="ListCmmsReordersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.Reorders;

/// <summary>Handles <see cref="ListCmmsReordersQuery"/>.</summary>
/// <param name="requests">The requests.</param>
/// <param name="desk">The reorder desk.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListCmmsReordersQueryHandler(IRepository<CmmsReorderRequest> requests, CmmsReorderDesk desk, IGridQuery gridQuery)
    : IRequestHandler<ListCmmsReordersQuery, GridResult<CmmsReorderRequestDto>>
{
    private static readonly GridColumnMap<CmmsReorderRequest> Columns = new GridColumnMap<CmmsReorderRequest>()
        .Add("id", x => x.Id)
        .Add("number", x => x.Number)
        .Add("status", x => x.Status)
        .Add("trigger", x => x.Trigger)
        .Add("product_id", x => x.ProductId)
        .Add("quantity", x => x.Quantity)
        .Add("created_at", x => x.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<CmmsReorderRequestDto>> Handle(ListCmmsReordersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CmmsReorderRequestDto>> HandleCoreAsync(ListCmmsReordersQuery request, CancellationToken cancellationToken)
    {
        var query = requests.Query();
        if (request.Status is { } status)
        {
            query = query.Where(x => x.Status == status);
        }

        if (request.ProductId is { } product)
        {
            query = query.Where(x => x.ProductId == product);
        }

        var ordered = query.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id);
        var result = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, x => x, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<CmmsReorderRequest> rows = result.IsValues ? [] : [.. result.Page!.Items];
        var described = (await desk.DescribeAsync(rows, cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return result.Map(x => described[x.Id]);
    }
}
