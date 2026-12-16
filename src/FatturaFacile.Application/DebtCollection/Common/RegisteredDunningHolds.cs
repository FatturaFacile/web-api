// <copyright file="RegisteredDunningHolds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>
/// The real <see cref="IDunningHoldSource"/>: the exclusions that were not released (a customer, or one open item) and the payment plans
/// that are active (the open items they list, or every item of the customer when the list is empty) keep their items out of the proposal.
/// </summary>
/// <param name="exclusions">The exclusions.</param>
/// <param name="plans">The payment plans.</param>
public sealed class RegisteredDunningHolds(IRepository<DunningExclusion> exclusions, IRepository<DunningPaymentPlan> plans) : IDunningHoldSource
{
    /// <summary>The reason given to the items covered by an active payment plan.</summary>
    public const string PaymentPlanReason = "payment_plan";

    /// <inheritdoc/>
    public async Task<IReadOnlyList<DunningHold>> ListAsync(CancellationToken cancellationToken)
    {
        var excluded = await exclusions.ListAsync(e => e.ReleasedAt == null, cancellationToken).ConfigureAwait(false);
        var planned = await plans.ListAsync(p => p.Status == DunningPlanStatuses.Active, cancellationToken).ConfigureAwait(false);
        return
        [
            .. excluded.Select(e => new DunningHold(e.CustomerId, e.ReceivableItemId is { } item ? [item] : [], e.Type)),
            .. planned.Select(p => new DunningHold(p.CustomerId, [.. DunningJson.Ids(p.ReceivableItemIds)], PaymentPlanReason)),
        ];
    }
}
