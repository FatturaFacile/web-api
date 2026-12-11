// <copyright file="GetSubscriptionProrationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.SubscriptionBilling.Common;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Handles <see cref="GetSubscriptionProrationQuery"/> (Laravel "SubscriptionController::prorationPreview").
/// </summary>
/// <param name="loader">The subscription loader.</param>
/// <param name="proration">The pro rata changes.</param>
/// <param name="calendar">The calendar of the active company.</param>
public sealed class GetSubscriptionProrationQueryHandler(SubscriptionLoader loader, SubscriptionProration proration, ITenantCalendar calendar)
    : IRequestHandler<GetSubscriptionProrationQuery, ProrationDto>
{
    /// <inheritdoc/>
    public Task<ProrationDto> Handle(GetSubscriptionProrationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProrationDto> HandleCoreAsync(GetSubscriptionProrationQuery query, CancellationToken cancellationToken)
    {
        var context = await loader.LoadAsync(query.SubscriptionId, cancellationToken).ConfigureAwait(false);
        var (plan, tiers) = query.NewPlanId is { } planId
            ? await loader.LoadPlanAsync(planId, cancellationToken).ConfigureAwait(false)
            : (context.Plan, context.Tiers);
        var effective = query.EffectiveDate ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return await proration.CalculateAsync(context, plan, tiers, effective, query.Quantity, cancellationToken).ConfigureAwait(false);
    }
}
