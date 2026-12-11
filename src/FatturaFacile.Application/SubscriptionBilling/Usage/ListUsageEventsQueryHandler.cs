// <copyright file="ListUsageEventsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Usage;

/// <summary>
/// Handles <see cref="ListUsageEventsQuery"/> (Laravel "UsageBillingController::listUsageEvents").
/// </summary>
/// <param name="events">The usage records.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListUsageEventsQueryHandler(IRepository<UsageEvent> events, IGridQuery gridQuery)
    : IRequestHandler<ListUsageEventsQuery, GridResult<UsageEventDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<UsageEventDto>> Handle(ListUsageEventsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<UsageEventDto>> HandleCoreAsync(ListUsageEventsQuery request, CancellationToken cancellationToken)
    {
        var query = events.Query();
        if (request.SubscriptionId is { } subscriptionId)
        {
            query = query.Where(e => e.SubscriptionId == subscriptionId);
        }

        if (!string.IsNullOrEmpty(request.MetricCode))
        {
            var code = request.MetricCode;
            query = query.Where(e => e.MetricCode == code);
        }

        var source = query.OrderByDescending(e => e.EventTimestamp).ThenBy(e => e.Id);
        var result = await gridQuery.ExecuteAsync(source, UsageEventGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<UsageEventDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<UsageEventDto>([.. page.Items.Select(UsageEventDto.From)], page.Total, page.CurrentPage, page.PerPage));
    }
}
