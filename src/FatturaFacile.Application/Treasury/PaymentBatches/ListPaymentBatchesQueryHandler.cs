// <copyright file="ListPaymentBatchesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Handles <see cref="ListPaymentBatchesQuery"/>: the list shows the batches without their payments.
/// </summary>
/// <param name="batches">The batches.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListPaymentBatchesQueryHandler(IRepository<PaymentBatch> batches, IGridQuery gridQuery)
    : IRequestHandler<ListPaymentBatchesQuery, GridResult<PaymentBatchDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PaymentBatchDto>> Handle(ListPaymentBatchesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PaymentBatchDto>> HandleCoreAsync(ListPaymentBatchesQuery request, CancellationToken cancellationToken)
    {
        var status = request.Status;
        var query = batches.Query();
        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(b => b.Status == status);
        }

        if (Guid.TryParse(request.BankAccountId, out var accountId))
        {
            query = query.Where(b => b.BankAccountId == accountId);
        }

        var source = query.OrderByDescending(b => b.ExecutionDate).ThenByDescending(b => b.Id);
        var result = await gridQuery.ExecuteAsync(source, PaymentBatchGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<PaymentBatchDto>(values);
        }

        var page = result.Page!;
        var items = page.Items.Select(b => PaymentBatchPresenter.Present(b, lines: null)).ToList();
        return GridResult.FromPage(new GridPagedResult<PaymentBatchDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
