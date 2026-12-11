// <copyright file="ChangeSubscriptionQuantityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Changes the seats of the plan line of a subscription: an increase is invoiced, a decrease credited, pro rata for the rest of the
/// billed period.
/// </summary>
/// <param name="SubscriptionId">The subscription.</param>
public sealed record ChangeSubscriptionQuantityCommand(Guid SubscriptionId) : ICommand<SubscriptionDto>, ITransactionalRequest
{
    /// <summary>Gets the quantity after the change (required, above 0, at most 1,000,000).</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the day the change takes effect (today when omitted).</summary>
    public Optional<DateOnly?> EffectiveDate { get; init; }

    /// <summary>Gets why the quantity changes (at most 255 characters).</summary>
    public Optional<string?> Reason { get; init; }
}
