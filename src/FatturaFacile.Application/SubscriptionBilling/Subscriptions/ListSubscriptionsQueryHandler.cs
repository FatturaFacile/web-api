// <copyright file="ListSubscriptionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Handles <see cref="ListSubscriptionsQuery"/> (Laravel "SubscriptionController::index").
/// </summary>
/// <param name="subscriptions">The subscriptions.</param>
/// <param name="plans">The plans.</param>
/// <param name="customers">The contacts.</param>
/// <param name="reader">The subscription presenter.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListSubscriptionsQueryHandler(
    IRepository<Subscription> subscriptions,
    IRepository<SubscriptionPlan> plans,
    IRepository<Contact> customers,
    SubscriptionReader reader,
    IGridQuery gridQuery) : IRequestHandler<ListSubscriptionsQuery, GridResult<SubscriptionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<SubscriptionDto>> Handle(ListSubscriptionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    private IQueryable<Subscription> Narrow(IQueryable<Subscription> query, ListSubscriptionsQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim().ToLowerInvariant();
            var planIds = plans.Query().Where(p => p.Name.ToLower().Contains(term)).Select(p => p.Id);
            var customerIds = customers.Query()
                .Where(c => c.CompanyName!.ToLower().Contains(term)
                    || c.FirstName!.ToLower().Contains(term)
                    || c.LastName!.ToLower().Contains(term))
                .Select(c => c.Id);
            query = query.Where(s => s.SubscriptionNumber.ToLower().Contains(term)
                || s.Name!.ToLower().Contains(term)
                || planIds.Contains(s.PlanId)
                || customerIds.Contains(s.CustomerId));
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(s => s.Status == status);
        }

        if (request.CustomerId is { } customer)
        {
            query = query.Where(s => s.CustomerId == customer);
        }

        return query;
    }

    private async Task<GridResult<SubscriptionDto>> HandleCoreAsync(ListSubscriptionsQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(subscriptions.Query(), request).OrderByDescending(s => s.CreatedAt).ThenBy(s => s.Id);
        var result = await gridQuery.ExecuteAsync(source, SubscriptionGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<SubscriptionDto>(values);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync([.. page.Items], detailed: false, cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<SubscriptionDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
