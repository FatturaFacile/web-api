// <copyright file="SuspendSubscriptionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Suspends a live subscription until it is reactivated (an administrative stop: a pause without a resume day).
/// </summary>
/// <param name="SubscriptionId">The subscription.</param>
public sealed record SuspendSubscriptionCommand(Guid SubscriptionId) : ICommand<SubscriptionDto>, ITransactionalRequest
{
    /// <summary>Gets why the subscription is suspended (at most 255 characters; "Administrative suspension" when omitted).</summary>
    public Optional<string?> Reason { get; init; }
}
