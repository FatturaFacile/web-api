// <copyright file="DowngradeSubscriptionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Moves a subscription to a plan costing less per period; the unused part of the billed period is credited with a credit note.
/// </summary>
/// <param name="SubscriptionId">The subscription.</param>
public sealed record DowngradeSubscriptionCommand(Guid SubscriptionId) : ICommand<SubscriptionDto>, ITransactionalRequest, IChangePlanRequest
{
    /// <summary>Gets the new plan (required: an available plan of the company).</summary>
    public Optional<Guid?> NewPlanId { get; init; }

    /// <summary>Gets the quantity (seats) after the change.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the day the change takes effect (today when omitted).</summary>
    public Optional<DateOnly?> EffectiveDate { get; init; }

    /// <summary>Gets why the plan changes (at most 255 characters).</summary>
    public Optional<string?> ChangeReason { get; init; }
}
