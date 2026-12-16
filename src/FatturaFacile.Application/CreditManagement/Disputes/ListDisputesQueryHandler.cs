// <copyright file="ListDisputesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Disputes;

/// <summary>Handles <see cref="ListDisputesQuery"/>.</summary>
/// <param name="disputes">The disputes.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class ListDisputesQueryHandler(IRepository<CreditDispute> disputes, IGridQuery gridQuery, DisputePresenter presenter)
    : IRequestHandler<ListDisputesQuery, GridResult<DisputeDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<DisputeDto>> Handle(ListDisputesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<DisputeDto>> HandleCoreAsync(ListDisputesQuery request, CancellationToken cancellationToken)
    {
        var query = disputes.Query();
        if (request.Status is { Length: > 0 } status)
        {
            query = query.Where(d => d.Status == status);
        }

        if (Guid.TryParse(request.CustomerId, out var customer))
        {
            query = query.Where(d => d.CustomerId == customer);
        }

        if (Guid.TryParse(request.CaseId, out var caseId))
        {
            query = query.Where(d => d.CaseId == caseId);
        }

        var ordered = query.OrderByDescending(d => d.OpenedOn).ThenByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id);
        var result = await gridQuery.ExecuteAsync(ordered, DisputeGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<DisputeDto>(values);
        }

        var page = result.Page!;
        var items = await presenter.ListAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<DisputeDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
