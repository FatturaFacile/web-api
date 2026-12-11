// <copyright file="IChangePlanRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// The form of a plan change, an upgrade or a downgrade.
/// </summary>
public interface IChangePlanRequest
{
    /// <summary>Gets the new plan.</summary>
    public Optional<Guid?> NewPlanId { get; }

    /// <summary>Gets the quantity (seats) after the change.</summary>
    public Optional<decimal?> Quantity { get; }

    /// <summary>Gets the day the change takes effect.</summary>
    public Optional<DateOnly?> EffectiveDate { get; }

    /// <summary>Gets why the plan changes.</summary>
    public Optional<string?> ChangeReason { get; }
}
