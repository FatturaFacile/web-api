// <copyright file="TreasuryErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Treasury.Common;

/// <summary>
/// The business errors of the treasury module, worded like the Laravel "TreasuryOperationException" messages.
/// </summary>
public static class TreasuryErrors
{
    /// <summary>The code of the missing bank account.</summary>
    public const string BankAccountNotFoundCode = "treasury_bank_account_not_found";

    /// <summary>The code of a transfer between an account and itself.</summary>
    public const string TransferSameAccountCode = "treasury_transfer_same_account";

    /// <summary>The code of a transfer between accounts in two currencies.</summary>
    public const string TransferCurrencyCode = "treasury_transfer_currency_mismatch";

    /// <summary>The code of a transfer with an inactive account.</summary>
    public const string TransferAccountsInactiveCode = "treasury_transfer_accounts_inactive";

    /// <summary>The code of a movement account without a ledger account.</summary>
    public const string BankAccountNotLinkedCode = "treasury_bank_account_not_linked";

    /// <summary>The code of a movement of a closed account.</summary>
    public const string BankAccountInactiveCode = "treasury_bank_account_inactive";

    /// <summary>The code of a charge whose ledger account is not configured.</summary>
    public const string ChargeAccountNotConfiguredCode = "treasury_charge_account_not_configured";

    /// <summary>The code of a balance history over more than a year.</summary>
    public const string BalancePeriodCode = "treasury_balance_period_too_long";

    /// <summary>The code of a configured ledger account that does not exist.</summary>
    public const string LedgerAccountUnknownCode = "treasury_ledger_account_unknown";

    /// <summary>The code of the missing cash register.</summary>
    public const string CashRegisterNotFoundCode = "treasury_cash_register_not_found";

    /// <summary>The code of the missing payment proposal.</summary>
    public const string PaymentProposalNotFoundCode = "treasury_payment_proposal_not_found";

    /// <summary>The code of a cash register that is not in use.</summary>
    public const string CashRegisterInactiveCode = "treasury_cash_register_inactive";

    /// <summary>The code of a movement dated on a closed day.</summary>
    public const string CashDayClosedCode = "treasury_cash_day_closed";

    /// <summary>The code of a payment the cash register cannot cover.</summary>
    public const string CashNotEnoughCode = "treasury_cash_not_enough";

    /// <summary>The code of a closing that skips a day.</summary>
    public const string CashClosingOutOfOrderCode = "treasury_cash_closing_out_of_order";

    /// <summary>The code of a payment proposal with no invoice.</summary>
    public const string ProposalEmptyCode = "treasury_proposal_empty";

    /// <summary>The code of a payment proposal that was decided already.</summary>
    public const string ProposalNotDraftCode = "treasury_proposal_not_draft";

    /// <summary>The code of the approval of a proposal by its author.</summary>
    public const string ProposalSelfApprovalCode = "treasury_proposal_self_approval";

    /// <summary>The code of a proposal whose invoices changed.</summary>
    public const string ProposalChangedCode = "treasury_proposal_changed";

    /// <summary>The code of a request that lost a race on its client key .</summary>
    public const string KeyInProgressCode = "treasury_idempotency_in_progress";

    /// <summary>The code of the missing pagoPA notice.</summary>
    public const string PagoPaNoticeNotFoundCode = "treasury_pagopa_notice_not_found";

    /// <summary>The code of the cancellation of a pagoPA notice that is not pending any more.</summary>
    public const string PagoPaNoticeNotCancellableCode = "treasury_pagopa_notice_not_cancellable";

    /// <summary>The code of the payment of a pagoPA notice that is not pending any more.</summary>
    public const string PagoPaNoticeNotPayableCode = "treasury_pagopa_notice_not_payable";

    /// <summary>The code of two pagoPA notices that took the same payment identifier at once.</summary>
    public const string PagoPaIuvConflictCode = "treasury_pagopa_iuv_conflict";

    /// <summary>The code of the missing recurring item.</summary>
    public const string RecurringItemNotFoundCode = "treasury_recurring_item_not_found";

    /// <summary>The code of the missing cash forecast.</summary>
    public const string CashForecastNotFoundCode = "treasury_cash_forecast_not_found";

    /// <summary>
    /// The bank account does not exist.
    /// </summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException BankAccountNotFound() => new(BankAccountNotFoundCode, "The bank account does not exist.", parameters: null);

    /// <summary>
    /// A transfer names the same bank account twice.
    /// </summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException TransferSameAccount() =>
        new(TransferSameAccountCode, "to_bank_account_id", "The two bank accounts of a transfer must differ.");

    /// <summary>
    /// A transfer moves money between two currencies.
    /// </summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException TransferCurrency() =>
        new(TransferCurrencyCode, "to_bank_account_id", "An internal transfer moves money between accounts in the same currency.");

    /// <summary>
    /// A transfer names an account that is closed or missing.
    /// </summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException TransferAccountsInactive() =>
        new(TransferAccountsInactiveCode, "to_bank_account_id", "Both bank accounts must be active accounts of the company.");

    /// <summary>
    /// A bank account is not linked to a ledger account, so a movement cannot be posted.
    /// </summary>
    /// <param name="iban">The IBAN of the account.</param>
    /// <param name="field">The field of the request.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException BankAccountNotLinked(string iban, string field) =>
        new(BankAccountNotLinkedCode, field, $"The bank account {iban} is not linked to a ledger account.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["iban"] = iban });

    /// <summary>
    /// A charge is booked on a closed bank account.
    /// </summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException BankAccountInactive() =>
        new(BankAccountInactiveCode, "bank_account_id", "The bank account is not active.");

    /// <summary>
    /// The ledger account of a charge type is not set in the banking preferences.
    /// </summary>
    /// <param name="setting">The preference that holds the account code.</param>
    /// <param name="field">The field of the request the error is reported under.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ChargeAccountNotConfigured(string setting, string field = "movement_type") =>
        new(ChargeAccountNotConfiguredCode, field, $"Set the ledger account \"{setting}\" in the banking preferences first.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["setting"] = setting });

    /// <summary>
    /// The ledger account code of the banking preferences does not exist or is not active.
    /// </summary>
    /// <param name="code">The code (or the identifier) of the account.</param>
    /// <param name="field">The field of the request the error is reported under.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException LedgerAccountUnknown(string code, string field = "movement_type") =>
        new(LedgerAccountUnknownCode, field, $"The ledger account {code} does not exist or is not active.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code });

    /// <summary>
    /// A balance history asks for a year or more.
    /// </summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException BalancePeriodTooLong() =>
        new(BalancePeriodCode, "to_date", "The period is at most one year.");

    /// <summary>
    /// The cash register does not exist.
    /// </summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException CashRegisterNotFound() => new(CashRegisterNotFoundCode, "The cash register does not exist.", parameters: null);

    /// <summary>
    /// The payment proposal does not exist.
    /// </summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException PaymentProposalNotFound() => new(PaymentProposalNotFoundCode, "The payment proposal does not exist.", parameters: null);

    /// <summary>
    /// A movement or a closing asks for a register that is not in use.
    /// </summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException CashRegisterInactive() =>
        new(CashRegisterInactiveCode, "cash_register", "The cash register is not active.");

    /// <summary>
    /// A movement is dated on a day that is already closed.
    /// </summary>
    /// <param name="closedUntil">The last closed day.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException CashDayClosed(DateOnly closedUntil)
    {
        var day = closedUntil.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        return new(CashDayClosedCode, "movement_date", $"The cash register is closed up to {day}.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["date"] = day });
    }

    /// <summary>
    /// A payment would take more cash out of the register than it holds.
    /// </summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException CashNotEnough() =>
        new(CashNotEnoughCode, "amount", "The cash register does not hold enough cash for this payment.");

    /// <summary>
    /// A day is closed while later movements exist.
    /// </summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException CashClosingOutOfOrder() =>
        new(CashClosingOutOfOrderCode, "closing_date", "Movements dated after this day exist: close the days in order.");

    /// <summary>
    /// No open supplier invoice matches the criteria of a payment proposal.
    /// </summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ProposalEmpty() =>
        new(ProposalEmptyCode, "due_until", "No open supplier invoice matches the proposal criteria.");

    /// <summary>
    /// A payment proposal that was decided already is decided again.
    /// </summary>
    /// <param name="number">The number of the proposal.</param>
    /// <param name="status">The status of the proposal.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ProposalNotDraft(string number, string status) =>
        new(ProposalNotDraftCode, "proposal", $"Payment proposal {number} is {status}, not a draft.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number, ["status"] = status });

    /// <summary>
    /// The author of a payment proposal approves it.
    /// </summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ProposalSelfApproval() =>
        new(ProposalSelfApprovalCode, "approver", "Segregation of duties: a payment proposal must be approved by someone other than its author.");

    /// <summary>
    /// An invoice of a payment proposal changed after the proposal was prepared.
    /// </summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ProposalChanged() =>
        new(ProposalChangedCode, "proposal", "An invoice of the proposal changed since it was prepared: reject it and prepare a new one.");

    /// <summary>
    /// Two requests with the same client key raced, and this one lost: a retry returns the movement the other recorded.
    /// </summary>
    /// <returns>The exception.</returns>
    public static ConflictException KeyInProgress() =>
        new(KeyInProgressCode, "An operation with this idempotency key is still in progress.");

    /// <summary>The pagoPA notice does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException PagoPaNoticeNotFound() => new(PagoPaNoticeNotFoundCode, "The pagoPA notice does not exist.", parameters: null);

    /// <summary>The recurring item does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException RecurringItemNotFound() => new(RecurringItemNotFoundCode, "The recurring item does not exist.", parameters: null);

    /// <summary>The cash forecast does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException CashForecastNotFound() => new(CashForecastNotFoundCode, "The cash forecast does not exist.", parameters: null);

    /// <summary>Only a pending pagoPA notice can be cancelled.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException PagoPaNoticeNotCancellable() =>
        new(PagoPaNoticeNotCancellableCode, "status", "Only a pending notice can be cancelled.");

    /// <summary>Only a pending pagoPA notice can be marked as paid.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException PagoPaNoticeNotPayable() =>
        new(PagoPaNoticeNotPayableCode, "status", "Only a pending notice can be marked as paid.");

    /// <summary>Another request took the payment identifier this notice was going to use.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException PagoPaIuvConflict() =>
        new(PagoPaIuvConflictCode, "Another notice took the same payment identifier: retry.");
}
