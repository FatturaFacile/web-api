// <copyright file="ListTransferDiscrepanciesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Handles <see cref="ListTransferDiscrepanciesQuery"/>.
/// </summary>
/// <param name="discrepancies">The discrepancies.</param>
/// <param name="gridQuery">The grid query executor.</param>
public sealed class ListTransferDiscrepanciesQueryHandler(IRepository<TransferDiscrepancy> discrepancies, IGridQuery gridQuery)
    : IRequestHandler<ListTransferDiscrepanciesQuery, GridResult<TransferDiscrepancyDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TransferDiscrepancyDto>> Handle(ListTransferDiscrepanciesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<TransferDiscrepancyDto>> HandleCoreAsync(ListTransferDiscrepanciesQuery request, CancellationToken cancellationToken)
    {
        var query = discrepancies.Query();
        if (request.Status is { } status)
        {
            query = query.Where(d => d.Status == status);
        }

        var ordered = query.OrderByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id);
        var page = await gridQuery.ExecuteAsync(ordered, TransferDiscrepancyListing.Columns, request.Grid, found => found, cancellationToken).ConfigureAwait(false);
        return page.Page is null ? GridResult.FromValues<TransferDiscrepancyDto>(page.Values!) : page.Map(TransferDiscrepancyDto.From);
    }
}
