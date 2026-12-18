// <copyright file="BillingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>The rule violations of the project billing engine.</summary>
public static class BillingErrors
{
    /// <summary>The project has no billing contract.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ContractNotFound() => new("prj_billing_contract_not_found", "The project has no billing contract.", parameters: null);

    /// <summary>The certificate does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException SalNotFound() => new("prj_billing_sal_not_found", "SAL certificate not found.", parameters: null);

    /// <summary>The contract was changed by someone else.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException VersionConflict() => new("prj_billing_version_conflict", "The contract was changed by someone else: reload and try again.");

    /// <summary>The contract is closed.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException ContractClosed() => new("prj_billing_contract_closed", "The billing contract is closed and can no longer be changed.");

    /// <summary>The status move is not allowed.</summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The target status.</param>
    /// <returns>The exception.</returns>
    public static ConflictException InvalidTransition(string from, string to) =>
        new("prj_billing_invalid_status_transition", $"The contract cannot move from {from} to {to}.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = from, ["to"] = to });

    /// <summary>A contract billed by progress needs a value to activate.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException ValueRequiredToActivate() => new("prj_billing_contract_value_required", "The contract value must be positive to bill by progress.");

    /// <summary>A contract billed by progress needs a value.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ValueRequired() => new("prj_billing_contract_value_required", "contract_total_value", "The contract value must be positive to bill by progress.");

    /// <summary>A retainer needs an allowance.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException RetainerAllowanceRequired() =>
        new("prj_billing_retainer_allowance_required", "prepaid_hours_allowance", "A retainer contract needs prepaid hours or a prepaid amount.");

    /// <summary>A percentage is out of range.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException PercentOutOfRange() => new("prj_billing_percent_out_of_range", "advance_payment_percent", "Percentages must be between 0 and 100.");

    /// <summary>The release at warranty expiry needs its date.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WarrantyDateRequired() =>
        new("prj_billing_warranty_date_required", "retention_release_date", "State the warranty end date for a release at warranty expiry.");

    /// <summary>The rate card does not exist.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException RateCardInvalid() => new("prj_billing_rate_card_invalid", "rate_card_id", "The selected rate card id is invalid.");

    /// <summary>The contract is not active.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException ContractNotBillable() => new("prj_billing_contract_not_billable", "The billing contract is not active.");

    /// <summary>The model does not allow this billing.</summary>
    /// <param name="model">The billing model.</param>
    /// <returns>The exception.</returns>
    public static ConflictException ModelNotAllowed(string model) =>
        new("prj_billing_model_not_allowed", $"The {model} model does not allow this kind of billing.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["model"] = model });

    /// <summary>There is nothing to bill.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NothingToBill() => new("prj_billing_nothing_to_bill", "up_to_date", "There is nothing to bill up to the given date.");

    /// <summary>The cap was reached.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException CapReached() => new("prj_billing_cap_reached", "up_to_date", "The billing cap of the contract has been reached.");

    /// <summary>The milestone is not completed.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException MilestoneNotCompleted() => new("prj_billing_milestone_not_completed", "Only a completed milestone can be billed.");

    /// <summary>The milestone was already billed.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException MilestoneAlreadyBilled() => new("prj_billing_milestone_already_billed", "The milestone was already billed.");

    /// <summary>The milestone has no amount.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException MilestoneNoAmount() => new("prj_billing_milestone_no_amount", "milestone", "The milestone has no billing amount.");

    /// <summary>A certificate is already open.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException SalOpenExists() =>
        new("prj_billing_sal_open_exists", "A SAL certificate is already open: invoice or cancel it before drafting another.");

    /// <summary>The final certificate was issued.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException SalAlreadyFinal() => new("prj_billing_sal_already_final", "The final SAL certificate (100%) was already issued.");

    /// <summary>The completion does not advance.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException CompletionNotAdvancing() =>
        new("prj_billing_completion_not_advancing", "cumulative_completion_percent", "The cumulative completion must exceed the previous one and cannot exceed 100%.");

    /// <summary>The certificate cannot take the operation in its status.</summary>
    /// <param name="status">The status of the certificate.</param>
    /// <returns>The exception.</returns>
    public static ConflictException SalInvalidTransition(string status) =>
        new("prj_billing_sal_invalid_transition", $"The SAL certificate is {status}: the operation is not allowed.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>The amount to release is not valid.</summary>
    /// <param name="balance">The retention held.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException RetentionAmountInvalid(decimal balance)
    {
        var held = balance.ToString("0.00", CultureInfo.InvariantCulture);
        return new(
            "prj_billing_retention_amount_invalid",
            "amount",
            $"The amount to release must be positive and not exceed the retention held ({held}).",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["balance"] = held });
    }

    /// <summary>The contract has no prepaid retainer.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException NotARetainer() => new("prj_billing_not_a_retainer_contract", "The contract does not provide a prepaid hour bank.");

    /// <summary>Nothing was topped up.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException TopUpEmpty() => new("prj_billing_top_up_empty", "hours", "State the hours or the amount to top up.");

    /// <summary>The project has a billing contract, so it is billed through the contract.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException ContractExists() =>
        new("prj_billing_contract_exists", "The project has a billing contract: bill it through the contract (cap, retention and retainer apply).");

    /// <summary>A project that has a billing contract cannot be deleted.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException ProjectHasBilling() => new("prj_project_has_billing", "A billing contract is set up on the project.");

    /// <summary>The release needs the acceptance.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException AcceptanceRequired() => new("prj_billing_retention_acceptance_required", "The release requires the acceptance to be confirmed.");

    /// <summary>The warranty has not expired.</summary>
    /// <param name="date">The end of the warranty.</param>
    /// <returns>The exception.</returns>
    public static ConflictException WarrantyNotExpired(string date) =>
        new("prj_billing_retention_warranty_not_expired", $"The warranty has not expired yet (expires {date}).", new Dictionary<string, object?>(StringComparer.Ordinal) { ["date"] = date });

    /// <summary>The release needs a completed milestone.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException RetentionMilestoneNotCompleted() =>
        new("prj_billing_retention_milestone_not_completed", "The release requires a completed milestone of the project.");

    /// <summary>The milestone of the release is not a milestone of the project.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ReleaseMilestoneInvalid() => new("prj_billing_release_milestone_invalid", "milestone_id", "The selected milestone id is invalid.");
}
