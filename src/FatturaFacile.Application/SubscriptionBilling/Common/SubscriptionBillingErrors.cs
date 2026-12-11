// <copyright file="SubscriptionBillingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The errors of subscription billing.
/// </summary>
public static class SubscriptionBillingErrors
{
    /// <summary>The code of a plan that does not exist.</summary>
    public const string PlanNotFoundCode = "subscription_billing_plan_not_found";

    /// <summary>The code of a subscription that does not exist.</summary>
    public const string SubscriptionNotFoundCode = "subscription_billing_subscription_not_found";

    /// <summary>The code of a subscription that cannot take the action in its status.</summary>
    public const string InvalidTransitionCode = "subscription_billing_invalid_transition";

    /// <summary>Gets the error of a plan that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException PlanNotFound() => new(PlanNotFoundCode, "The plan does not exist.", parameters: null);

    /// <summary>Gets the error of a subscription that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException SubscriptionNotFound() => new(SubscriptionNotFoundCode, "The subscription does not exist.", parameters: null);

    /// <summary>Gets the error of an action a subscription cannot take in its status.</summary>
    /// <param name="status">The status of the subscription.</param>
    /// <param name="action">The action.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException InvalidTransition(string status, string action) =>
        new(
            InvalidTransitionCode,
            "status",
            $"A subscription in status {status} cannot {action}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status, ["action"] = action });
}
