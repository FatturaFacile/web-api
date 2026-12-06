// <copyright file="ListBillingPlansQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// Handles <see cref="ListBillingPlansQuery"/>.
/// </summary>
/// <param name="plans">The billing plan repository.</param>
/// <param name="items">The billing plan item repository.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListBillingPlansQueryHandler(
    IRepository<BillingSchedule> plans,
    IRepository<BillingScheduleItem> items,
    IGridQuery gridQuery,
    IMapper mapper)
    : IRequestHandler<ListBillingPlansQuery, GridResult<BillingPlanDto>>
{
    /// <inheritdoc />
    public Task<GridResult<BillingPlanDto>> Handle(ListBillingPlansQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<BillingPlanDto>> HandleCoreAsync(ListBillingPlansQuery request, CancellationToken cancellationToken)
    {
        var query = plans.Query();
        if (request.SalesOrderId is { } orderId)
        {
            query = query.Where(p => p.SalesOrderId == orderId);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            query = query.Where(p => p.Status == status);
        }

        var result = await gridQuery.ExecuteAsync(
            query.OrderByDescending(p => p.CreatedAt).ThenBy(p => p.Id),
            BillingPlanListing.Columns,
            request.Grid,
            rows => rows.ProjectTo<BillingPlanDto>(mapper.ConfigurationProvider),
            cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result;
        }

        var planIds = page.Items.Select(p => p.Id).ToList();
        var rows = (await items.ListAsync(i => planIds.Contains(i.BillingScheduleId), cancellationToken).ConfigureAwait(false))
            .OrderBy(i => i.TargetDate).ThenBy(i => i.Id)
            .GroupBy(i => i.BillingScheduleId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<BillingPlanItemDto>)[.. g.Select(mapper.Map<BillingPlanItemDto>)]);
        return result.Map(plan => plan with { Items = rows.GetValueOrDefault(plan.Id) ?? [] });
    }
}
