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

    /// <summary>The code of a subscription held by an approval.</summary>
    public const string PendingApprovalCode = "subscription_billing_pending_approval";

    /// <summary>The code of a subscription that is already closed.</summary>
    public const string AlreadyClosedCode = "subscription_billing_already_closed";

    /// <summary>The code of a plan change to a plan with another currency or interval.</summary>
    public const string PlanMismatchCode = "subscription_billing_plan_mismatch";

    /// <summary>The code of an upgrade to a cheaper plan.</summary>
    public const string UseDowngradeCode = "subscription_billing_use_downgrade";

    /// <summary>The code of a downgrade to a dearer plan.</summary>
    public const string UseUpgradeCode = "subscription_billing_use_upgrade";

    /// <summary>The code of a quantity change of a subscription without a plan line.</summary>
    public const string NoQuantityItemCode = "subscription_billing_no_quantity_item";

    /// <summary>The code of a collection failure on an invoice that is not an unpaid invoice of the subscription.</summary>
    public const string InvoiceNotUnpaidCode = "subscription_billing_invoice_not_unpaid";

    /// <summary>The code of an indexation of a subscription without a clause.</summary>
    public const string NoIndexationClauseCode = "subscription_billing_no_indexation_clause";

    /// <summary>The code of an indexation whose base index is not recorded.</summary>
    public const string BaseIndexMissingCode = "subscription_billing_base_index_missing";

    /// <summary>The code of an indexation with no index published after the base month.</summary>
    public const string NewIndexMissingCode = "subscription_billing_new_index_missing";

    /// <summary>The code of a usage record on a line that is not metered.</summary>
    public const string UsageItemNotMeteredCode = "subscription_billing_usage_item_not_metered";

    /// <summary>The code of a usage record on a closed subscription.</summary>
    public const string UsageSubscriptionClosedCode = "subscription_billing_usage_subscription_closed";

    /// <summary>The code of a billing run that does not exist.</summary>
    public const string BillingRunNotFoundCode = "subscription_billing_run_not_found";

    /// <summary>The code of a revenue contract that does not exist.</summary>
    public const string RevenueContractNotFoundCode = "subscription_billing_revenue_contract_not_found";

    /// <summary>The code of a portal link that does not open the subscriptions.</summary>
    public const string PortalLinkInvalidCode = "subscription_billing_portal_link_invalid";

    /// <summary>The code of a portal link limited to another record.</summary>
    public const string PortalLinkScopedCode = "subscription_billing_portal_link_scoped";

    /// <summary>Gets the error of a usage record on a line that is not metered.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException UsageItemNotMetered() =>
        new(UsageItemNotMeteredCode, "subscription_item_id", "The subscription item is not a metered item of a live subscription.");

    /// <summary>Gets the error of a usage record on a closed subscription.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException UsageSubscriptionClosed() =>
        new(UsageSubscriptionClosedCode, "subscription_item_id", "The subscription of the item is closed and takes no more usage.");

    /// <summary>Gets the error of a billing run that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException BillingRunNotFound() => new(BillingRunNotFoundCode, "The billing run does not exist.", parameters: null);

    /// <summary>Gets the error of a revenue contract that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException RevenueContractNotFound() => new(RevenueContractNotFoundCode, "The revenue contract does not exist.", parameters: null);

    /// <summary>Gets the error of a portal link that is unknown, expired, revoked or of another area.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException PortalLinkInvalid() => new(PortalLinkInvalidCode, "Invalid or expired portal link.", parameters: null);

    /// <summary>Gets the error of a portal link limited to a record, which gives no access to the subscriptions.</summary>
    /// <returns>The exception (HTTP 403).</returns>
    public static ForbiddenAccessException PortalLinkScoped() => new(PortalLinkScopedCode, "This portal link does not give access to these records.");

    /// <summary>Gets the error of a subscription held by an approval workflow.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException PendingApproval() =>
        new(PendingApprovalCode, "status", "The subscription is waiting for an approval and cannot be changed.");

    /// <summary>Gets the error of a subscription that is already cancelled or expired.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException AlreadyClosed() =>
        new(AlreadyClosedCode, "status", "The subscription is already closed.");

    /// <summary>Gets the error of a plan change to a plan billed in another currency or interval.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException PlanMismatch() =>
        new(PlanMismatchCode, "new_plan_id", "The new plan must have the currency and the billing interval of the subscription.");

    /// <summary>Gets the error of an upgrade that would lower the price.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException UseDowngrade() =>
        new(UseDowngradeCode, "new_plan_id", "The new plan costs less: use a downgrade.");

    /// <summary>Gets the error of a downgrade that would raise the price.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException UseUpgrade() =>
        new(UseUpgradeCode, "new_plan_id", "The new plan costs more: use an upgrade.");

    /// <summary>Gets the error of a quantity change of a subscription without a plan line.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException NoQuantityItem() =>
        new(NoQuantityItemCode, "quantity", "The subscription has no plan line whose quantity can change.");

    /// <summary>Gets the error of a collection failure on an invoice that is not an unpaid invoice of the subscription.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException InvoiceNotUnpaid() =>
        new(InvoiceNotUnpaidCode, "invoice_id", "The invoice is not an unpaid issued invoice of this subscription.");

    /// <summary>Gets the error of an indexation of a subscription without an indexation clause.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException NoIndexationClause() =>
        new(NoIndexationClauseCode, "indexation_type", "The subscription has no indexation clause.");

    /// <summary>Gets the error of an indexation whose base index is not recorded.</summary>
    /// <param name="indexType">The index.</param>
    /// <param name="month">The base month, as "yyyy-MM".</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException BaseIndexMissing(string indexType, string month) =>
        new(
            BaseIndexMissingCode,
            "indexation_base_month",
            $"The base {indexType} index of {month} is not available.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["index"] = indexType, ["month"] = month });

    /// <summary>Gets the error of an indexation with no index published after the base month.</summary>
    /// <param name="indexType">The index.</param>
    /// <param name="from">The base month, as "yyyy-MM".</param>
    /// <param name="to">The latest month allowed, as "yyyy-MM".</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException NewIndexMissing(string indexType, string from, string to) =>
        new(
            NewIndexMissingCode,
            "effective_date",
            $"No {indexType} index is published after {from} up to {to}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["index"] = indexType, ["from"] = from, ["to"] = to });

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
