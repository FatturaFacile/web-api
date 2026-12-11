// <copyright file="ListRevenueContractsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Revenue;

/// <summary>
/// Handles <see cref="ListRevenueContractsQuery"/> (Laravel "RevenueRecognitionController::listContracts").
/// </summary>
/// <param name="contracts">The revenue contracts.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListRevenueContractsQueryHandler(IRepository<RevenueContract> contracts, IGridQuery gridQuery)
    : IRequestHandler<ListRevenueContractsQuery, GridResult<RevenueContractDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RevenueContractDto>> Handle(ListRevenueContractsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RevenueContractDto>> HandleCoreAsync(ListRevenueContractsQuery request, CancellationToken cancellationToken)
    {
        var query = contracts.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(c => c.Status == status);
        }

        var source = query.OrderByDescending(c => c.InceptionDate).ThenBy(c => c.Id);
        var result = await gridQuery.ExecuteAsync(source, RevenueContractGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<RevenueContractDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<RevenueContractDto>([.. page.Items.Select(c => RevenueContractDto.From(c, obligations: null))], page.Total, page.CurrentPage, page.PerPage));
    }
}
