// <copyright file="RecordUsageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Usage;

/// <summary>
/// Records a usage event on a metered line of a live subscription (idempotent on its key). The usage is billed in arrears with the
/// next invoice of the subscription.
/// </summary>
public sealed record RecordUsageCommand : ICommand<UsageEventDto>, ITransactionalRequest
{
    /// <summary>Gets the metered line (required).</summary>
    public Optional<Guid?> SubscriptionItemId { get; init; }

    /// <summary>Gets the metric consumed (required, at most 50 characters).</summary>
    public Optional<string?> MetricCode { get; init; }

    /// <summary>Gets the quantity consumed (required, from 0 to 999999999).</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets when it was consumed (now when omitted, never in the future).</summary>
    public Optional<DateTime?> EventTimestamp { get; init; }

    /// <summary>Gets the key that makes a retry safe (at most 120 characters, generated when omitted).</summary>
    public Optional<string?> IdempotencyKey { get; init; }

    /// <summary>Gets the free data, as raw JSON.</summary>
    public Optional<string?> Metadata { get; init; }
}
