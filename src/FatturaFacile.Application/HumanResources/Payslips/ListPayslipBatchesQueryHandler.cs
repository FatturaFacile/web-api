// <copyright file="ListPayslipBatchesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Payslips;

/// <summary>Handles <see cref="ListPayslipBatchesQuery"/>.</summary>
/// <param name="batches">The batches.</param>
/// <param name="payslips">The payslip access.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListPayslipBatchesQueryHandler(IRepository<PayslipSplitBatch> batches, PayslipAccess payslips, IGridQuery gridQuery) : IRequestHandler<ListPayslipBatchesQuery, GridResult<PayslipBatchDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PayslipBatchDto>> Handle(ListPayslipBatchesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PayslipBatchDto>> HandleCoreAsync(ListPayslipBatchesQuery request, CancellationToken cancellationToken)
    {
        await payslips.RequireSensitiveAsync(cancellationToken).ConfigureAwait(false);
        var result = await gridQuery.ExecuteAsync(batches.Query().OrderByDescending(x => x.CreatedAt), PayslipBatchListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(x => payslips.View(x));
    }
}
