// <copyright file="CancelSubscriptionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Cancels a subscription immediately (with a credit note for the unused days unless the refund is switched off) or at the end of the
/// term (after one more term when the notice period of an automatically renewing term has passed).
/// </summary>
/// <param name="SubscriptionId">The subscription.</param>
public sealed record CancelSubscriptionCommand(Guid SubscriptionId) : ICommand<SubscriptionDto>, ITransactionalRequest
{
    /// <summary>Gets why the subscription is cancelled (required, at most 255 characters).</summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>Gets the code of the reason ("other" when omitted).</summary>
    public Optional<string?> ReasonCode { get; init; }

    /// <summary>Gets the kind of cancellation: immediate (the default) or end_of_term.</summary>
    public Optional<string?> CancellationType { get; init; }

    /// <summary>Gets the day an immediate cancellation takes effect (today when omitted); refused for end_of_term.</summary>
    public Optional<DateOnly?> CancellationDate { get; init; }

    /// <summary>Gets a value indicating whether the unused days of an immediate cancellation are credited (true when omitted).</summary>
    public Optional<bool?> Refund { get; init; }
}
