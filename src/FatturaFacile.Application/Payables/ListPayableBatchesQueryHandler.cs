// <copyright file="ListPayableBatchesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Lists the payment batches (Laravel "PaymentRunService::paginate").
/// </summary>
/// <param name="runs">The payment runs.</param>
/// <param name="presenter">The batch presenter.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListPayableBatchesQueryHandler(IRepository<PayablePaymentRun> runs, PayableBatchPresenter presenter, IGridQuery gridQuery)
    : IRequestHandler<ListPayableBatchesQuery, GridResult<PayableBatchDto>>
{
    /// <inheritdoc />
    public Task<GridResult<PayableBatchDto>> Handle(ListPayableBatchesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PayableBatchDto>> HandleCoreAsync(ListPayableBatchesQuery request, CancellationToken cancellationToken)
    {
        var query = runs.Query();
        if (PayableInputs.Text(request.Filter.Status) is { } clientStatus)
        {
            var status = PaymentRunStatuses.FromClient(clientStatus);
            query = query.Where(r => r.Status == status);
        }

        var result = await gridQuery.ExecuteAsync(
            query.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id),
            PayableBatchListing.Columns,
            request.Grid,
            rows => rows,
            cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<PayableBatchDto>(values);
        }

        var page = result.Page!;
        var batches = new List<PayableBatchDto>(page.Items.Count);
        foreach (var run in page.Items)
        {
            batches.Add(await presenter.ToDtoAsync(run, cancellationToken).ConfigureAwait(false));
        }

        return GridResult.FromPage(new GridPagedResult<PayableBatchDto>(batches, page.Total, page.CurrentPage, page.PerPage));
    }
}
