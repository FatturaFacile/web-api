// <copyright file="ListIndexationAdjustmentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Indexation;

/// <summary>
/// Handles <see cref="ListIndexationAdjustmentsQuery"/> (Laravel "IndexationController::adjustments").
/// </summary>
/// <param name="adjustments">The adjustments.</param>
public sealed class ListIndexationAdjustmentsQueryHandler(IRepository<IndexationAdjustment> adjustments)
    : IRequestHandler<ListIndexationAdjustmentsQuery, IReadOnlyList<IndexationAdjustmentDto>>
{
    private const int Limit = 200;

    /// <inheritdoc/>
    public Task<IReadOnlyList<IndexationAdjustmentDto>> Handle(ListIndexationAdjustmentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<IndexationAdjustmentDto>> HandleCoreAsync(ListIndexationAdjustmentsQuery request, CancellationToken cancellationToken)
    {
        var subscriptionId = request.SubscriptionId;
        var found = await adjustments.ListAsync(a => subscriptionId == null || a.SubscriptionId == subscriptionId, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderByDescending(a => a.EffectiveDate).ThenByDescending(a => a.CreatedAt).Take(Limit).Select(IndexationAdjustmentDto.From)];
    }
}
