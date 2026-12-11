// <copyright file="ListSubscriptionPlansQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Plans;

/// <summary>
/// Handles <see cref="ListSubscriptionPlansQuery"/>.
/// </summary>
/// <param name="plans">The plans.</param>
/// <param name="reader">The plan presenter.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListSubscriptionPlansQueryHandler(IRepository<SubscriptionPlan> plans, PlanReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListSubscriptionPlansQuery, GridResult<PlanDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PlanDto>> Handle(ListSubscriptionPlansQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<SubscriptionPlan> Narrow(IQueryable<SubscriptionPlan> query, ListSubscriptionPlansQuery request)
    {
        if (!string.IsNullOrEmpty(request.Interval))
        {
            var interval = request.Interval;
            query = query.Where(p => p.BillingInterval == interval);
        }

        if (request.IsActive is { } active)
        {
            query = query.Where(p => p.IsActive == active);
        }

        return query;
    }

    private async Task<GridResult<PlanDto>> HandleCoreAsync(ListSubscriptionPlansQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(plans.Query(), request).OrderBy(p => p.Name).ThenBy(p => p.Id);
        var result = await gridQuery.ExecuteAsync(source, SubscriptionPlanGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<PlanDto>(values);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<PlanDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
