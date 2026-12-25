// <copyright file="ListCustomsImportBillsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.ImportBills;

/// <summary>Handles <see cref="ListCustomsImportBillsQuery"/>.</summary>
/// <param name="bills">The bills.</param>
/// <param name="store">The presentation of a bill.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListCustomsImportBillsQueryHandler(IRepository<CustomsImportBill> bills, CustomsImportBillStore store, IGridQuery gridQuery)
    : IRequestHandler<ListCustomsImportBillsQuery, GridResult<CustomsImportBillDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CustomsImportBillDto>> Handle(ListCustomsImportBillsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CustomsImportBillDto>> HandleCoreAsync(ListCustomsImportBillsQuery request, CancellationToken cancellationToken)
    {
        var ordered = bills.Query().OrderByDescending(b => b.BillDate).ThenByDescending(b => b.Id);
        var page = await gridQuery.ExecuteAsync(ordered, CustomsListings.ImportBills, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(store.Present);
    }
}
