// <copyright file="ApplySubscriptionIndexationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Indexation;

/// <summary>
/// Applies the indexation of a subscription: the recurring fee is adjusted with the inflation index (once per cycle) and the
/// recalculation sheet is recorded.
/// </summary>
/// <param name="SubscriptionId">The subscription.</param>
public sealed record ApplySubscriptionIndexationCommand(Guid SubscriptionId) : ICommand<IndexationAdjustmentDto>, ITransactionalRequest
{
    /// <summary>Gets the day the adjustment takes effect (the next indexation day when omitted).</summary>
    public Optional<DateOnly?> EffectiveDate { get; init; }
}
