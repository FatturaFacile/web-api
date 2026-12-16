// <copyright file="CreditManagementErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.CreditManagement.Common;

/// <summary>The business errors of the credit scoring (Laravel "credit_errors").</summary>
public static class CreditManagementErrors
{
    /// <summary>The customer does not exist in the company.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException UnknownCustomer() =>
        new("credit_management_customer_not_found", "customer_id", "The customer does not exist in this company.");

    /// <summary>The customer does not exist in the company, for a read that answers 404.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException CustomerNotFound() => new("credit_management_customer_not_found", "The customer does not exist in this company.", parameters: null);

    /// <summary>The scorecard factor does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException FactorNotFound() => new("credit_management_factor_not_found", "The scorecard factor was not found.", parameters: null);

    /// <summary>The rating band does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException BandNotFound() => new("credit_management_band_not_found", "The rating band was not found.", parameters: null);

    /// <summary>The score does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException ScoreNotFound() => new("credit_management_score_not_found", "The score was not found.", parameters: null);

    /// <summary>The factor code is used by another factor.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException FactorCodeTaken() => new("credit_management_factor_code_taken", "code", "The code has already been taken.");

    /// <summary>The score range overlaps another band.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException BandOverlap() => new("credit_management_band_overlap", "min_score", "The score range overlaps another rating band.");

    /// <summary>The band code is used by another band.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException BandCodeTaken() => new("credit_management_band_code_taken", "code", "Another rating band already uses this code.");

    /// <summary>The company already has a scorecard.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ScorecardAlreadyConfigured() =>
        new("credit_management_scorecard_already_configured", "scorecard", "The company already has scorecard factors or rating bands: change them instead of creating the defaults.");

    /// <summary>No factor is active.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException MissingFactors() =>
        new("credit_management_scorecard_missing_factors", "customer_id", "The scorecard has no active factor: add at least one factor before scoring.");

    /// <summary>No band contains the score.</summary>
    /// <param name="score">The score.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NoBand(string score) =>
        new(
            "credit_management_scorecard_no_band",
            "customer_id",
            "No rating band contains the score " + score + ": adjust the score ranges of the rating bands.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["score"] = score });

    /// <summary>A manual factor has no valid value.</summary>
    /// <param name="code">The factor code.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ManualMissing(string code) =>
        new(
            "credit_management_scorecard_manual_missing",
            "manual_inputs." + code,
            "Enter a value from 0 to 100 for the manual factor " + code + ".",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code });

    /// <summary>The customer has not been scored yet.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ScoreMissing() =>
        new("credit_management_score_missing", "customer_id", "The customer has no score yet: score the customer before asking for a proposal.");

    /// <summary>The credit limit request does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException LimitRequestNotFound() => new("credit_management_limit_request_not_found", "The credit limit request was not found.", parameters: null);

    /// <summary>The customer already has a request waiting for a decision.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException LimitRequestPending() =>
        new("credit_management_limit_pending_exists", "customer_id", "The customer already has a credit limit request waiting for a decision.");

    /// <summary>No limit was asked and no score proposes one.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException LimitAmountMissing() =>
        new("credit_management_limit_amount_missing", "requested_limit", "Enter the requested limit: there is no score to propose one from.");

    /// <summary>Only a pending request can be decided or cancelled.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException LimitNotPending() =>
        new("credit_management_limit_not_pending", "status", "Only a pending request can be decided or cancelled.");

    /// <summary>The requester cannot decide the request.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException LimitSameUser() =>
        new("credit_management_limit_same_user", "status", "The user who made the request cannot decide it.");

    /// <summary>A limit above the proposal needs a note.</summary>
    /// <param name="proposed">The proposed limit, as text.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException LimitNoteRequired(string proposed) =>
        new(
            "credit_management_limit_note_required",
            "decision_note",
            "The limit is above the proposal of " + proposed + ": explain the decision in a note.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["proposed"] = proposed });

    /// <summary>The limit cannot be valid until a past day.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException LimitValidUntilPast() =>
        new("credit_management_limit_valid_until_past", "valid_until", "The limit cannot be valid until a day in the past.");

    /// <summary>The insurance policy does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException InsurancePolicyNotFound() => new("credit_management_insurance_policy_not_found", "The insurance policy was not found.", parameters: null);

    /// <summary>The insurance cover does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException InsuranceCoverNotFound() => new("credit_management_insurance_cover_not_found", "The insurance cover was not found.", parameters: null);

    /// <summary>The policy ends before it starts.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InsuranceDates() =>
        new("credit_management_insurance_dates", "ends_on", "The policy must end after it starts.");

    /// <summary>The policy is not in force today.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InsurancePolicyNotActive() =>
        new("credit_management_insurance_policy_not_active", "policy_id", "The policy is not in force today.");

    /// <summary>The cover outlasts the policy.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InsurancePeriod() =>
        new("credit_management_insurance_period", "expires_on", "The cover cannot last beyond the end of the policy.");

    /// <summary>The customer already has a live cover under the policy.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InsuranceDuplicate() =>
        new("credit_management_insurance_duplicate", "customer_id", "The customer already has a requested or granted cover under this policy.");

    /// <summary>The covers granted under the policy would go over its total cover.</summary>
    /// <param name="field">The field that is too high: "insured_limit" or "max_total_cover".</param>
    /// <param name="granted">The covers already granted, as text.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InsuranceTotalExceeded(string field, string granted) =>
        new(
            "credit_management_insurance_total_exceeded",
            field,
            "The covers granted under this policy (" + granted + ") would go over its total cover.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["granted"] = granted });

    /// <summary>The policy has covers, so it cannot be deleted.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InsurancePolicyHasCovers() =>
        new("credit_management_insurance_policy_has_covers", "policy", "The policy has covers: cancel it instead of deleting it.");

    /// <summary>The dunning strategy does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException StrategyNotFound() => new("credit_management_strategy_not_found", "The dunning strategy was not found.", parameters: null);

    /// <summary>A step is due before the previous one.</summary>
    /// <param name="index">The position of the step in the payload, from 0.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException StrategyDaysOrder(int index) =>
        new(
            "credit_management_strategy_days_order",
            "steps." + index.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".days_after_due",
            "The days after the due date cannot be lower than those of the previous step.");

    /// <summary>An open case is working with the strategy.</summary>
    /// <param name="field">The field that is refused: "steps" or "strategy".</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException StrategyInUse(string field) =>
        new("credit_management_strategy_in_use", field, "An open case is already working with the steps of this strategy.");

    /// <summary>The default strategy cannot be unmarked.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException StrategyDefaultRequired() =>
        new("credit_management_strategy_default_required", "is_default", "Mark another strategy as the default instead.");
}
