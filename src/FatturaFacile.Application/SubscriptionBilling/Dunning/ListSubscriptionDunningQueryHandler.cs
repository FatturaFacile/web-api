// <copyright file="ListSubscriptionDunningQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Dunning;

/// <summary>
/// Handles <see cref="ListSubscriptionDunningQuery"/> (Laravel "SubscriptionController::dunning").
/// </summary>
/// <param name="subscriptions">The subscriptions.</param>
/// <param name="records">The dunning cases.</param>
public sealed class ListSubscriptionDunningQueryHandler(IRepository<Subscription> subscriptions, IRepository<DunningRecord> records)
    : IRequestHandler<ListSubscriptionDunningQuery, IReadOnlyList<DunningRecordDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DunningRecordDto>> Handle(ListSubscriptionDunningQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<DunningRecordDto>> HandleCoreAsync(ListSubscriptionDunningQuery query, CancellationToken cancellationToken)
    {
        if (!await subscriptions.AnyAsync(s => s.Id == query.SubscriptionId, cancellationToken).ConfigureAwait(false))
        {
            throw SubscriptionBillingErrors.SubscriptionNotFound();
        }

        var cases = await records.ListAsync(r => r.SubscriptionId == query.SubscriptionId, cancellationToken).ConfigureAwait(false);
        return [.. cases.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id).Select(DunningRecordDto.From)];
    }
}
