// <copyright file="ListPaymentRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Lists the payment runs, newest first (Laravel "PaymentRunService::paginate"); the rows of a run are not loaded.
/// </summary>
/// <param name="runs">The payment runs.</param>
/// <param name="runItems">The rows of the runs.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListPaymentRunsQueryHandler(IRepository<PayablePaymentRun> runs, IRepository<PayablePaymentRunItem> runItems, IGridQuery gridQuery)
    : IRequestHandler<ListPaymentRunsQuery, GridResult<PaymentRunDto>>
{
    /// <inheritdoc />
    public Task<GridResult<PaymentRunDto>> Handle(ListPaymentRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PaymentRunDto>> HandleCoreAsync(ListPaymentRunsQuery request, CancellationToken cancellationToken)
    {
        var query = runs.Query();
        if (PayableInputs.Text(request.Filter.Status) is { } status)
        {
            query = query.Where(r => r.Status == status);
        }

        if (PayableInputs.Id(request.Filter.SupplierId) is { } supplier)
        {
            var paying = runItems.Query().Where(i => i.SupplierId == supplier).Select(i => i.PaymentRunId);
            query = query.Where(r => paying.Contains(r.Id));
        }

        var result = await gridQuery.ExecuteAsync(
            query.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id),
            PayableBatchListing.Columns,
            request.Grid,
            rows => rows,
            cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<PaymentRunDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<PaymentRunDto>([.. page.Items.Select(PaymentRunPresenter.ToSummary)], page.Total, page.CurrentPage, page.PerPage));
    }
}
