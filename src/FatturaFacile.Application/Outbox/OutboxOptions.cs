// <copyright file="OutboxOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Outbox;

namespace FatturaFacile.Application.Outbox;

/// <summary>The settings of the outbox relay, section "Outbox".</summary>
public sealed class OutboxOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "Outbox";

    /// <summary>Gets or sets a value indicating whether this host runs the relay.</summary>
    public bool RelayEnabled { get; set; } = true;

    /// <summary>Gets or sets the pause between two relay runs.</summary>
    public TimeSpan PollingInterval { get; set; } = TimeSpan.FromSeconds(5);

    /// <summary>Gets or sets the most messages read in one pass.</summary>
    public int BatchSize { get; set; } = 50;

    /// <summary>Gets or sets the most passes of one run; each pass delivers at most one event per aggregate.</summary>
    public int MaxPassesPerRun { get; set; } = 20;

    /// <summary>Gets or sets how long a claimed message is reserved; after it another relay takes it over.</summary>
    public TimeSpan LeaseDuration { get; set; } = TimeSpan.FromMinutes(1);

    /// <summary>Gets or sets the retries after the first attempt, before a message is dead-lettered.</summary>
    public int MaxRetries { get; set; } = 5;

    /// <summary>Gets or sets the delay after the first failure.</summary>
    public TimeSpan BaseRetryDelay { get; set; } = TimeSpan.FromSeconds(5);

    /// <summary>Gets or sets the longest delay between two attempts.</summary>
    public TimeSpan MaxRetryDelay { get; set; } = TimeSpan.FromMinutes(15);

    /// <summary>
    /// Gets or sets a value indicating whether a dead letter holds back the later events of its aggregate until it is
    /// replayed. Keeping it on preserves the order per aggregate.
    /// </summary>
    public bool DeadLetterBlocksAggregate { get; set; } = true;

    /// <summary>Builds the retry policy.</summary>
    /// <returns>The policy.</returns>
    public OutboxRetryPolicy ToRetryPolicy() => new(MaxRetries, BaseRetryDelay, MaxRetryDelay);
}
