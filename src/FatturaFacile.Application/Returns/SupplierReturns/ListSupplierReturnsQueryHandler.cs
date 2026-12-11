// <copyright file="ListSupplierReturnsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Handles <see cref="ListSupplierReturnsQuery"/>: the returns to the supplier of the company, the newest first.
/// </summary>
/// <param name="returns">The supplier returns.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="assembler">The assembler of the views.</param>
public sealed class ListSupplierReturnsQueryHandler(IRepository<SupplierReturn> returns, IGridQuery gridQuery, SupplierReturnAssembler assembler)
    : IRequestHandler<ListSupplierReturnsQuery, GridResult<SupplierReturnDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<SupplierReturnDto>> Handle(ListSupplierReturnsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private IQueryable<SupplierReturn> Narrow(ListSupplierReturnsQuery request)
    {
        var source = returns.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            source = source.Where(r => r.Status == status);
        }

        if (Guid.TryParse(request.SupplierId, out var supplierId))
        {
            source = source.Where(r => r.SupplierId == supplierId);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var needle = request.Search.Trim();
            source = source.Where(r => r.ReturnNumber.Contains(needle) || (r.TrackingNumber != null && r.TrackingNumber.Contains(needle)));
        }

        return source;
    }

    private async Task<GridResult<SupplierReturnDto>> HandleCoreAsync(ListSupplierReturnsQuery request, CancellationToken cancellationToken)
    {
        var ordered = Narrow(request).OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.ReturnNumber).ThenBy(r => r.Id);
        var result = await gridQuery.ExecuteAsync(ordered, SupplierReturnGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<SupplierReturnDto>(values);
        }

        var page = result.Page!;
        var built = await assembler.BuildAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<SupplierReturnDto>([.. built], page.Total, page.CurrentPage, page.PerPage));
    }
}
