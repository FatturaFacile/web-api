// <copyright file="ListMarginOverridesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Pricing.MarginOverrides;

/// <summary>
/// Handles <see cref="ListMarginOverridesQuery"/> (Laravel "MarginApprovalController::index").
/// </summary>
/// <param name="approvals">The approvals.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListMarginOverridesQueryHandler(
    IRepository<MarginOverrideApproval> approvals,
    IGridQuery gridQuery) : IRequestHandler<ListMarginOverridesQuery, GridResult<MarginOverrideApprovalDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<MarginOverrideApprovalDto>> Handle(ListMarginOverridesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<MarginOverrideApprovalDto>> HandleCoreAsync(ListMarginOverridesQuery request, CancellationToken cancellationToken)
    {
        var source = approvals.Query();
        if (request.DocumentId is { } documentId)
        {
            source = source.Where(a => a.DocumentId == documentId);
        }

        var result = await gridQuery.ExecuteAsync(source.OrderByDescending(a => a.ApprovedAt).ThenByDescending(a => a.Id), MarginOverrideGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<MarginOverrideApprovalDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<MarginOverrideApprovalDto>([.. page.Items.Select(MarginOverridePresenter.Present)], page.Total, page.CurrentPage, page.PerPage));
    }
}
