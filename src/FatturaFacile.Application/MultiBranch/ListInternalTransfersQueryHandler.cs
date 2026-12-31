// <copyright file="ListInternalTransfersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="ListInternalTransfersQuery"/>.</summary>
/// <param name="transfers">The transfers.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="views">The transfer views.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListInternalTransfersQueryHandler(IRepository<Art36InternalTransfer> transfers, IGridQuery gridQuery, InternalTransferViews views, IMapper mapper)
    : IRequestHandler<ListInternalTransfersQuery, GridResult<InternalTransferDto>>
{
    private static readonly GridColumnMap<Art36InternalTransfer> Columns = new GridColumnMap<Art36InternalTransfer>()
        .Add("document_number", t => t.DocumentNumber)
        .Add("transfer_date", t => t.TransferDate)
        .Add("description", t => t.Description)
        .Add("taxable_amount", t => t.TaxableAmount);

    /// <inheritdoc/>
    public Task<GridResult<InternalTransferDto>> Handle(ListInternalTransfersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<InternalTransferDto>> HandleCoreAsync(ListInternalTransfersQuery request, CancellationToken cancellationToken)
    {
        var result = await gridQuery.ExecuteAsync(
            transfers.Query().OrderByDescending(t => t.TransferDate).ThenByDescending(t => t.DocumentNumber),
            Columns,
            request.Grid,
            q => q.ProjectTo<InternalTransferDto>(mapper.ConfigurationProvider),
            cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result;
        }

        var items = await views.CompleteAsync(page.Items, cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<InternalTransferDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
