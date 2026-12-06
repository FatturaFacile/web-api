// <copyright file="ListThreeWayMatchesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.ThreeWayMatching;

/// <summary>
/// Handles <see cref="ListThreeWayMatchesQuery"/>.
/// </summary>
/// <param name="logs">The three-way match logs.</param>
/// <param name="orders">The purchase orders.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListThreeWayMatchesQueryHandler(IRepository<ThreeWayMatchLog> logs, IRepository<PurchaseOrder> orders, IGridQuery gridQuery)
    : IRequestHandler<ListThreeWayMatchesQuery, GridResult<ThreeWayMatchLogDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ThreeWayMatchLogDto>> Handle(ListThreeWayMatchesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ThreeWayMatchLogDto>> HandleCoreAsync(ListThreeWayMatchesQuery request, CancellationToken cancellationToken)
    {
        var query = logs.Query();
        if (!string.IsNullOrWhiteSpace(request.MatchStatus))
        {
            var status = request.MatchStatus.Trim();
            query = query.Where(l => l.MatchStatus == status);
        }

        var ordered = query.OrderByDescending(l => l.EvaluatedAt).ThenBy(l => l.Id);
        var page = await gridQuery.ExecuteAsync(ordered, ThreeWayMatchListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var numbers = new Dictionary<Guid, string?>();
        if (page.Page is { } rowsOfPage)
        {
            var orderIds = rowsOfPage.Items.Select(l => l.PurchaseOrderId).Distinct().ToList();
            numbers = (await orders.ListAsync(o => orderIds.Contains(o.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id, o => o.PoNumber);
        }

        return page.Map(l => ThreeWayMatchPresenter.Map(l, numbers.GetValueOrDefault(l.PurchaseOrderId)));
    }
}
