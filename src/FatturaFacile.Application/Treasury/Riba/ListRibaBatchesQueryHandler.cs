// <copyright file="ListRibaBatchesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Treasury.PaymentBatches;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// Handles <see cref="ListRibaBatchesQuery"/> (Laravel "RibaPortfolioController::batches").
/// </summary>
/// <param name="batches">The payment batches.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListRibaBatchesQueryHandler(IRepository<PaymentBatch> batches, IGridQuery gridQuery)
    : IRequestHandler<ListRibaBatchesQuery, GridResult<RibaBatchListItemDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RibaBatchListItemDto>> Handle(ListRibaBatchesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RibaBatchListItemDto>> HandleCoreAsync(ListRibaBatchesQuery request, CancellationToken cancellationToken)
    {
        var status = request.Status;
        var query = batches.Query().Where(b => b.PaymentMethod == PaymentBatchMethods.Riba);
        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(b => b.Status == status);
        }

        if (Guid.TryParse(request.BankAccountId, out var accountId))
        {
            query = query.Where(b => b.BankAccountId == accountId);
        }

        var source = query.OrderByDescending(b => b.CreatedAt).ThenByDescending(b => b.Id);
        var result = await gridQuery.ExecuteAsync(source, PaymentBatchGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<RibaBatchListItemDto>(values);
        }

        var page = result.Page!;
        var items = page.Items.Select(b => new RibaBatchListItemDto(b.Id, b.BatchReference, b.BankAccountId, b.Status, b.ExecutionDate, b.TotalAmount, b.Currency, b.ItemCount)).ToList();
        return GridResult.FromPage(new GridPagedResult<RibaBatchListItemDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
