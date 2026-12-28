// <copyright file="ListInternalTransfersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResponsibilityCenters;
using MediatR;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Handles <see cref="ListInternalTransfersQuery"/>.</summary>
/// <param name="transfers">The transfers.</param>
/// <param name="views">The transfer views.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListInternalTransfersQueryHandler(IRepository<InternalTransfer> transfers, InternalTransferViews views, IGridQuery gridQuery)
    : IRequestHandler<ListInternalTransfersQuery, GridResult<InternalTransferDto>>
{
    private static readonly GridColumnMap<InternalTransfer> Columns = new GridColumnMap<InternalTransfer>()
        .Add("transfer_date", t => t.TransferDate)
        .Add("description", t => t.Description)
        .Add("pricing_rule", t => t.PricingRule)
        .Add("reference", t => t.Reference);

    /// <inheritdoc/>
    public Task<GridResult<InternalTransferDto>> Handle(ListInternalTransfersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<InternalTransferDto>> HandleCoreAsync(ListInternalTransfersQuery request, CancellationToken cancellationToken)
    {
        var query = transfers.Query();
        if (request.CenterId is { } center)
        {
            query = query.Where(t => t.FromCenterId == center || t.ToCenterId == center);
        }

        if (request.From is { } from)
        {
            query = query.Where(t => t.TransferDate >= from);
        }

        if (request.To is { } to)
        {
            query = query.Where(t => t.TransferDate <= to);
        }

        var result = await gridQuery.ExecuteAsync(
            query.OrderByDescending(t => t.TransferDate).ThenByDescending(t => t.Id), Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return GridResult.FromValues<InternalTransferDto>(result.Values!);
        }

        var items = await views.ViewAsync(page.Items, cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<InternalTransferDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
