// <copyright file="SaveDunningPolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Dunning;

/// <summary>
/// Saves the dunning policy of the company: the days of delay at which an unpaid invoice escalates, which must grow from the soft
/// reminder to the formal notice, the suspension and the termination.
/// </summary>
public sealed record SaveDunningPolicyCommand : ICommand<DunningPolicyDto>, ITransactionalRequest
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> PolicyName { get; init; }

    /// <summary>Gets the days of delay of the soft reminder.</summary>
    public Optional<int?> SoftReminderDays { get; init; }

    /// <summary>Gets the days of delay of the formal notice.</summary>
    public Optional<int?> FormalNoticeDays { get; init; }

    /// <summary>Gets the days of delay of the suspension.</summary>
    public Optional<int?> SuspensionDays { get; init; }

    /// <summary>Gets the days of delay of the termination.</summary>
    public Optional<int?> TerminationDays { get; init; }

    /// <summary>Gets the number of collection retries (0 to 10).</summary>
    public Optional<int?> MaxCollectionRetries { get; init; }

    /// <summary>Gets the days between two retries (1 to 30).</summary>
    public Optional<int?> RetryIntervalDays { get; init; }
}
