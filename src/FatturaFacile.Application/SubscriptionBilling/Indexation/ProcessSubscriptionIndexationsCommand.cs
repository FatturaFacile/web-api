// <copyright file="ProcessSubscriptionIndexationsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Indexation;

/// <summary>
/// Applies the adjustment of every subscription whose indexation day has come; a subscription whose index is not published yet is
/// reported as skipped and tried again the next time.
/// </summary>
public sealed record ProcessSubscriptionIndexationsCommand : ICommand<IndexationProcessResultDto>, ITransactionalRequest
{
    /// <summary>Gets the day the indexations are due on (today when omitted).</summary>
    public Optional<DateOnly?> AsOf { get; init; }
}
