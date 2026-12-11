// <copyright file="ExecuteBillingRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.BillingRuns;

/// <summary>
/// Bills every period due up to the run day plus the lookahead, for the company or one subscription: one invoice per subscription and
/// period, however many times it runs.
/// </summary>
public sealed record ExecuteBillingRunCommand : ICommand<BillingRunDto>, ITransactionalRequest
{
    /// <summary>Gets the run day (today when omitted, never in the future).</summary>
    public Optional<DateOnly?> RunDate { get; init; }

    /// <summary>Gets the days after the run day that are billed too (from 0 to 90, 0 when omitted).</summary>
    public Optional<int?> LookaheadDays { get; init; }

    /// <summary>Gets the only subscription to bill.</summary>
    public Optional<Guid?> SubscriptionId { get; init; }
}
