// <copyright file="DunningHold.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>A reason not to dun a customer or some of the open items of a customer: a manual exclusion, a legal hold or a payment plan.</summary>
/// <param name="CustomerId">The customer.</param>
/// <param name="ReceivableItemIds">The open items covered; empty means every open item of the customer.</param>
/// <param name="Reason">The reason shown in the proposal, for example "legal_hold" or "payment_plan".</param>
public sealed record DunningHold(Guid CustomerId, IReadOnlyCollection<Guid> ReceivableItemIds, string Reason)
{
    /// <summary>Tells whether the hold covers an open item.</summary>
    /// <param name="customerId">The customer of the item.</param>
    /// <param name="receivableItemId">The item.</param>
    /// <returns><see langword="true"/> when the item must not be dunned.</returns>
    public bool Covers(Guid customerId, Guid receivableItemId) =>
        CustomerId == customerId && (ReceivableItemIds.Count == 0 || ReceivableItemIds.Contains(receivableItemId));
}
