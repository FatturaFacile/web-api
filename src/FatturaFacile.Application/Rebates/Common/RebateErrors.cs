// <copyright file="RebateErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// The errors of the rebates module (Laravel "rebate_errors" dictionary): every code is the key "problems.&lt;code&gt;" of the
/// translations.
/// </summary>
public static class RebateErrors
{
    /// <summary>The code of an accrual run that does not exist.</summary>
    public const string RunNotFoundCode = "rebates_run_not_found";

    /// <summary>The code of a calculation date outside the period of the agreement.</summary>
    public const string AccrualDateOutsideCode = "rebates_accrual_date_outside";

    /// <summary>The code of a settlement with nothing open to settle.</summary>
    public const string NothingToSettleCode = "rebates_settlement_nothing_to_settle";

    /// <summary>The code of a customer settlement without the VAT rate of the credit note.</summary>
    public const string TaxRateRequiredCode = "rebates_settlement_tax_rate_required";

    /// <summary>The code of an accrual run requested for a customer agreement.</summary>
    public const string RunPurchaseOnlyCode = "rebates_run_purchase_only";

    /// <summary>The code of a run before the end of the latest posted run.</summary>
    public const string RunPeriodLockedCode = "rebates_run_period_locked";

    /// <summary>The code of the reversal of a run that is not posted.</summary>
    public const string RunNotPostedCode = "rebates_run_not_posted";

    /// <summary>The code of the reversal of a run that is not the latest.</summary>
    public const string RunNotLatestCode = "rebates_run_not_latest";

    /// <summary>The code of the reversal of a run whose accruals are settled.</summary>
    public const string RunAlreadySettledCode = "rebates_run_already_settled";

    /// <summary>The code of an agreement that does not exist.</summary>
    public const string AgreementNotFoundCode = "rebates_agreement_not_found";

    /// <summary>The code of a contribution that does not exist.</summary>
    public const string ContributionNotFoundCode = "rebates_contribution_not_found";

    /// <summary>The code of a structural change of an agreement that is no longer a draft.</summary>
    public const string AgreementLockedCode = "rebates_agreement_locked";

    /// <summary>The code of a change made on an outdated version of an agreement.</summary>
    public const string AgreementVersionConflictCode = "rebates_agreement_version_conflict";

    /// <summary>The code of an end date before the start date.</summary>
    public const string AgreementPeriodCode = "rebates_agreement_period";

    /// <summary>The code of the activation of an agreement that is not a draft.</summary>
    public const string AgreementNotDraftCode = "rebates_agreement_not_draft";

    /// <summary>The code of the activation of a tiered agreement without tiers.</summary>
    public const string AgreementTiersRequiredCode = "rebates_agreement_tiers_required";

    /// <summary>The code of the activation of a fixed bonus agreement without target or amount.</summary>
    public const string AgreementBonusRequiredCode = "rebates_agreement_bonus_required";

    /// <summary>The code of the activation of a marketing agreement without contributions.</summary>
    public const string AgreementContributionsRequiredCode = "rebates_agreement_contributions_required";

    /// <summary>The code of the closure of an agreement that is not active.</summary>
    public const string AgreementNotActiveCode = "rebates_agreement_not_active";

    /// <summary>The code of the deletion of an agreement that is not a draft.</summary>
    public const string AgreementDeleteDraftOnlyCode = "rebates_agreement_delete_draft_only";

    /// <summary>The code of a contribution added to a closed agreement.</summary>
    public const string ContributionAgreementClosedCode = "rebates_contribution_agreement_closed";

    /// <summary>The code of a change of a contribution that is no longer planned.</summary>
    public const string ContributionLockedCode = "rebates_contribution_locked";

    /// <summary>The code of a settlement proposal that does not exist.</summary>
    public const string SettlementNotFoundCode = "rebates_settlement_not_found";

    /// <summary>The code of a settlement proposal requested for a customer agreement.</summary>
    public const string SettlementPurchaseOnlyCode = "rebates_settlement_purchase_only";

    /// <summary>The code of a set-off without the supplier invoice.</summary>
    public const string SettlementInvoiceRequiredCode = "rebates_settlement_invoice_required";

    /// <summary>The code of a set-off against an invoice that is not an invoice of the supplier.</summary>
    public const string SettlementInvoiceNotFoundCode = "rebates_settlement_invoice_not_found";

    /// <summary>The code of a set-off against an invoice whose open balance does not cover the rebate.</summary>
    public const string SettlementInsufficientBalanceCode = "rebates_settlement_insufficient_open_balance";

    /// <summary>The code of a step that the status of the proposal does not allow.</summary>
    public const string SettlementInvalidTransitionCode = "rebates_settlement_invalid_transition";

    /// <summary>The code of a step made on an outdated version of a proposal.</summary>
    public const string SettlementVersionConflictCode = "rebates_settlement_version_conflict";

    /// <summary>The code of a set-off with VAT and no VAT account.</summary>
    public const string SettlementVatAccountRequiredCode = "rebates_settlement_vat_account_required";

    /// <summary>The code of a promotion that does not exist.</summary>
    public const string PromotionNotFoundCode = "rebates_promotion_not_found";

    /// <summary>The code of a promotion that ends before it starts.</summary>
    public const string PromotionPeriodCode = "rebates_promotion_period";

    /// <summary>The code of a percentage discount above 100.</summary>
    public const string PromotionPercentageMaxCode = "rebates_promotion_percentage_max";

    /// <summary>Gets the error of an agreement that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException AgreementNotFound() => new(AgreementNotFoundCode, "The rebate agreement does not exist.", parameters: null);

    /// <summary>Gets the error of a contribution that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException ContributionNotFound() => new(ContributionNotFoundCode, "The contribution does not exist.", parameters: null);

    /// <summary>Gets the error of a structural change of an agreement that is no longer a draft.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException AgreementLocked() =>
        new(AgreementLockedCode, "agreement", "Only the name, the notes and the end date of an agreement that is no longer a draft can be changed.");

    /// <summary>Gets the error of a change made on an outdated version.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException AgreementVersionConflict() =>
        new(AgreementVersionConflictCode, "version", "The agreement was changed by someone else. Reload it and try again.");

    /// <summary>Gets the error of an end date before the start date.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException AgreementPeriod() =>
        new(AgreementPeriodCode, "ends_on", "The end date cannot be before the start date.");

    /// <summary>Gets the error of the activation of an agreement that is not a draft.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException AgreementNotDraft() =>
        new(AgreementNotDraftCode, "agreement", "Only a draft agreement can be activated.");

    /// <summary>Gets the error of the activation of a tiered agreement without tiers.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException AgreementTiersRequired() =>
        new(AgreementTiersRequiredCode, "tiers", "Add at least one tier before activating the agreement.");

    /// <summary>Gets the error of the activation of a fixed bonus agreement without target or amount.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException AgreementBonusRequired() =>
        new(AgreementBonusRequiredCode, "fixed_bonus_target", "Enter the target and the amount of the fixed bonus.");

    /// <summary>Gets the error of the activation of a marketing agreement without contributions.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException AgreementContributionsRequired() =>
        new(AgreementContributionsRequiredCode, "contributions", "Add at least one contribution before activating the agreement.");

    /// <summary>Gets the error of the closure of an agreement that is not active.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException AgreementNotActive() =>
        new(AgreementNotActiveCode, "agreement", "The agreement is not active.");

    /// <summary>Gets the error of the deletion of an agreement that is not a draft.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException AgreementDeleteDraftOnly() =>
        new(AgreementDeleteDraftOnlyCode, "agreement", "Only a draft agreement without accruals can be deleted.");

    /// <summary>Gets the error of a contribution added to a closed agreement.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException ContributionAgreementClosed() =>
        new(ContributionAgreementClosedCode, "agreement", "The agreement is closed: contributions can no longer be added.");

    /// <summary>Gets the error of a change of a contribution that is no longer planned.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException ContributionLocked() =>
        new(ContributionLockedCode, "contribution", "Only a planned contribution can be changed or removed.");

    /// <summary>Gets the error of an accrual run that does not exist.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException RunNotFound() => new(RunNotFoundCode, "The accrual run does not exist.", parameters: null);

    /// <summary>Gets the error of a calculation date outside the period of the agreement.</summary>
    /// <param name="from">The first day of the agreement.</param>
    /// <param name="to">The last day of the agreement.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException AccrualDateOutside(DateOnly from, DateOnly to) =>
        new(
            AccrualDateOutsideCode,
            "as_of",
            "The date must fall between " + Day(from) + " and " + Day(to) + ".",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = Day(from), ["to"] = Day(to) });

    /// <summary>Gets the error of a settlement with nothing open to settle.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException NothingToSettle() =>
        new(NothingToSettleCode, "agreement", "There is no open rebate to settle.");

    /// <summary>Gets the error of a customer settlement without the VAT rate.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException TaxRateRequired() =>
        new(TaxRateRequiredCode, "tax_rate", "Enter the VAT rate of the credit note.");

    /// <summary>Gets the error of an accrual run requested for a customer agreement.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException RunPurchaseOnly() =>
        new(RunPurchaseOnlyCode, "agreement", "Accrual runs are only available for supplier agreements.");

    /// <summary>Gets the error of a run before the end of the latest posted run.</summary>
    /// <param name="date">The end of the latest posted run.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException RunPeriodLocked(DateOnly date) =>
        new(
            RunPeriodLockedCode,
            "period_end",
            "The periods up to " + Day(date) + " are locked by a posted run.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["date"] = Day(date) });

    /// <summary>Gets the error of the reversal of a run that is not posted.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException RunNotPosted() =>
        new(RunNotPostedCode, "run", "Only a posted run can be reversed.");

    /// <summary>Gets the error of the reversal of a run that is not the latest.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException RunNotLatest() =>
        new(RunNotLatestCode, "run", "Only the latest run can be reversed.");

    /// <summary>Gets the error of the reversal of a run whose accruals are settled.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException RunAlreadySettled() =>
        new(RunAlreadySettledCode, "run", "The accruals of the run are already settled or proposed for settlement.");

    /// <summary>Gets the error of a settlement proposal that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException SettlementNotFound() => new(SettlementNotFoundCode, "The settlement proposal does not exist.", parameters: null);

    /// <summary>Gets the error of a settlement proposal requested for a customer agreement.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException SettlementPurchaseOnly() =>
        new(SettlementPurchaseOnlyCode, "agreement", "Settlement proposals are available for supplier (purchase) agreements only.");

    /// <summary>Gets the error of a set-off without the supplier invoice.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException SettlementInvoiceRequired() =>
        new(SettlementInvoiceRequiredCode, "passive_invoice_id", "Choose the supplier invoice to set the rebate off against.");

    /// <summary>Gets the error of a set-off against an invoice that is not an invoice of the supplier of the agreement.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException SettlementInvoiceNotFound() =>
        new(SettlementInvoiceNotFoundCode, "passive_invoice_id", "The invoice does not exist or does not belong to the supplier of the agreement.");

    /// <summary>Gets the error of a set-off against an invoice whose open balance does not cover the rebate.</summary>
    /// <param name="open">The open balance of the invoice.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException SettlementInsufficientBalance(decimal open) =>
        new(
            SettlementInsufficientBalanceCode,
            "passive_invoice_id",
            "The open balance of the invoice (" + open.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + ") does not cover the rebate.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["open"] = open.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) });

    /// <summary>Gets the error of a step that the status of the proposal does not allow.</summary>
    /// <param name="status">The status of the proposal.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException SettlementInvalidTransition(string status) =>
        new(
            SettlementInvalidTransitionCode,
            "status",
            "This step is not allowed for a proposal that is " + status + ".",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>Gets the error of a step made on an outdated version of a proposal.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException SettlementVersionConflict() =>
        new(SettlementVersionConflictCode, "version", "The proposal was changed by someone else. Reload it and try again.");

    /// <summary>Gets the error of a set-off with VAT and no VAT account.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException SettlementVatAccountRequired() =>
        new(SettlementVatAccountRequiredCode, "vat_account_id", "Choose the VAT account to post the VAT of the rebate.");

    /// <summary>Gets the error of a promotion that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException PromotionNotFound() => new(PromotionNotFoundCode, "The promotion does not exist.", parameters: null);

    /// <summary>Gets the error of a promotion that ends before it starts.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException PromotionPeriod() =>
        new(PromotionPeriodCode, "ends_on", "The end date cannot be before the start date.");

    /// <summary>Gets the error of a percentage discount above 100.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException PromotionPercentageMax() =>
        new(PromotionPercentageMaxCode, "discount_value", "A percentage discount cannot exceed 100.");

    private static string Day(DateOnly date) => date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
}
