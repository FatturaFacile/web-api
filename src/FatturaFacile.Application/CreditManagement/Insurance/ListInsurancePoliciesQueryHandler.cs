// <copyright file="ListInsurancePoliciesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>Handles <see cref="ListInsurancePoliciesQuery"/>.</summary>
/// <param name="policies">The policies.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class ListInsurancePoliciesQueryHandler(IRepository<CreditInsurancePolicy> policies, IGridQuery gridQuery, InsurancePresenter presenter)
    : IRequestHandler<ListInsurancePoliciesQuery, GridResult<InsurancePolicyDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<InsurancePolicyDto>> Handle(ListInsurancePoliciesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<InsurancePolicyDto>> HandleCoreAsync(ListInsurancePoliciesQuery request, CancellationToken cancellationToken)
    {
        var query = policies.Query();
        if (request.Status is { Length: > 0 } status)
        {
            query = query.Where(p => p.Status == status);
        }

        var ordered = query.OrderByDescending(p => p.StartsOn).ThenByDescending(p => p.Id);
        var result = await gridQuery.ExecuteAsync(ordered, InsurancePolicyGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<InsurancePolicyDto>(values);
        }

        var page = result.Page!;
        var items = await presenter.PoliciesAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<InsurancePolicyDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
