// <copyright file="PauseSubscriptionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Pauses a live subscription, optionally until a day: it resumes by itself on that day or when it is reactivated, and the periods that
/// end during the pause are not billed.
/// </summary>
/// <param name="SubscriptionId">The subscription.</param>
public sealed record PauseSubscriptionCommand(Guid SubscriptionId) : ICommand<SubscriptionDto>, ITransactionalRequest
{
    /// <summary>Gets why the subscription is paused (at most 255 characters; "Paused" when omitted).</summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>Gets the day the pause ends: after today.</summary>
    public Optional<DateOnly?> ResumeOn { get; init; }
}
