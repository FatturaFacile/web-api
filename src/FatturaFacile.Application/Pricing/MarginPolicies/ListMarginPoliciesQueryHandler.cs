// <copyright file="ListMarginPoliciesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Pricing.MarginPolicies;

/// <summary>
/// Handles <see cref="ListMarginPoliciesQuery"/> (Laravel "PricingCrudController::index"): the margin policies of the tenant,
/// newest first.
/// </summary>
/// <param name="policies">The margin policies.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListMarginPoliciesQueryHandler(
    IRepository<MarginPolicy> policies,
    IGridQuery gridQuery) : IRequestHandler<ListMarginPoliciesQuery, GridResult<MarginPolicyDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<MarginPolicyDto>> Handle(ListMarginPoliciesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<MarginPolicyDto>> HandleCoreAsync(ListMarginPoliciesQuery request, CancellationToken cancellationToken)
    {
        var source = policies.Query();
        if (!string.IsNullOrWhiteSpace(request.Scope))
        {
            var scope = request.Scope;
            source = source.Where(p => p.Scope == scope);
        }

        if (request.ScopeId is { } scopeId)
        {
            source = source.Where(p => p.ScopeId == scopeId);
        }

        var result = await gridQuery.ExecuteAsync(source.OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id), MarginPolicyGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<MarginPolicyDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<MarginPolicyDto>([.. page.Items.Select(MarginPolicyPresenter.Present)], page.Total, page.CurrentPage, page.PerPage));
    }
}
