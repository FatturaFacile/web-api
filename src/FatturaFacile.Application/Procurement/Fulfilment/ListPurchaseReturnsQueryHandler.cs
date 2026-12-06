// <copyright file="ListPurchaseReturnsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Handles <see cref="ListPurchaseReturnsQuery"/>: a page of returns, each with its lines as the Laravel resource shows them.
/// </summary>
/// <param name="returns">The purchase returns.</param>
/// <param name="reader">The return reader.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListPurchaseReturnsQueryHandler(IRepository<PurchaseReturn> returns, PurchaseReturnReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListPurchaseReturnsQuery, GridResult<PurchaseReturnDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PurchaseReturnDto>> Handle(ListPurchaseReturnsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PurchaseReturnDto>> HandleCoreAsync(ListPurchaseReturnsQuery request, CancellationToken cancellationToken)
    {
        var ordered = returns.Query().OrderByDescending(r => r.ReturnDate).ThenBy(r => r.Id);
        var page = await gridQuery.ExecuteAsync(ordered, PurchaseReturnListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var lines = page.Page is { } rowsOfPage
            ? await reader.LinesOfAsync([.. rowsOfPage.Items.Select(r => r.Id)], cancellationToken).ConfigureAwait(false)
            : new Dictionary<Guid, IReadOnlyList<PurchaseReturnLine>>();
        return page.Map(r => FulfilmentPresenter.MapReturn(r, lines.TryGetValue(r.Id, out var rowsOfReturn) ? rowsOfReturn : []));
    }
}
