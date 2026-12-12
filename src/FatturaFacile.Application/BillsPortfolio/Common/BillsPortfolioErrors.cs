// <copyright file="BillsPortfolioErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>
/// The business errors of the bills and checks portfolio, worded like the Laravel "PortfolioException" messages.
/// </summary>
public static class BillsPortfolioErrors
{
    /// <summary>Gets the error of a missing effect.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException EffectNotFound() => new("bills_portfolio_effect_not_found", "Effect not found.", parameters: null);

    /// <summary>Gets the error of a change to an effect that left the vault.</summary>
    /// <param name="status">The status of the effect.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException EffectNotEditable(string status) =>
        new("bills_portfolio_effect_not_editable", "status", "The effect has left the vault and cannot be changed.", Parameters(("status", status)));

    /// <summary>Gets the error of a receivable effect without a valid customer.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CustomerRequired() => new("bills_portfolio_customer_required", "customer_id", "A receivable effect needs a customer.");

    /// <summary>Gets the error of a payable bill without a valid supplier.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException SupplierRequired() => new("bills_portfolio_supplier_required", "supplier_id", "A supplier is required.");

    /// <summary>Gets the error of a number already used by an effect of the same type.</summary>
    /// <param name="number">The number.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException DuplicateNumber(string number) =>
        new("bills_portfolio_duplicate_effect_number", "effect_number", $"An effect of the same type with number {number} already exists.", Parameters(("number", number)));

    /// <summary>Gets the error of a schedule item listed twice.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException DuplicateAllocation() =>
        new("bills_portfolio_duplicate_allocation", "allocations", "The same schedule item is listed more than once.");

    /// <summary>Gets the error of an installment that cannot be covered.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InstallmentNotOpen() =>
        new("bills_portfolio_installment_not_open", "allocations", "The installment is not open or is already covered by another effect.");

    /// <summary>Gets the error of an installment of another customer.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InstallmentCustomerMismatch() =>
        new("bills_portfolio_installment_customer_mismatch", "allocations", "The installment belongs to another customer.");

    /// <summary>Gets the error of an installment in another currency.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InstallmentCurrencyMismatch() =>
        new("bills_portfolio_installment_currency_mismatch", "allocations", "The installment has a different currency than the effect.");

    /// <summary>Gets the error of an amount above what is open.</summary>
    /// <param name="open">What is open.</param>
    /// <param name="requested">What was asked.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException AboveOpen(decimal open, decimal requested) =>
        new("bills_portfolio_allocation_exceeds_open", "allocations", "The amount exceeds the open balance.", Parameters(("open", Money(open)), ("requested", Money(requested))));

    /// <summary>Gets the error of allocations above the amount of the effect.</summary>
    /// <param name="effect">The amount of the effect.</param>
    /// <param name="allocated">The sum of the allocations.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException AboveEffect(decimal effect, decimal allocated) =>
        new("bills_portfolio_allocation_exceeds_effect", "allocations", "The covered items exceed the amount of the effect.", Parameters(("effect", Money(effect)), ("allocated", Money(allocated))));

    /// <summary>Gets the error of a missing supplier open item.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException OpenItemNotFound() => new("bills_portfolio_open_item_not_found", "Supplier open item not found.", parameters: null);

    /// <summary>Gets the error of an open item of another supplier.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException OpenItemSupplierMismatch() =>
        new("bills_portfolio_open_item_supplier_mismatch", "allocations", "The open item belongs to another supplier.");

    /// <summary>Gets the error of an open item that cannot be paid.</summary>
    /// <param name="status">The status of the item.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException OpenItemNotPayable(string status) =>
        new("bills_portfolio_open_item_not_payable", "allocations", "The open item cannot be paid.", Parameters(("status", status)));

    /// <summary>Gets the error of an open item in another currency than the effect.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException OpenItemCurrencyMismatch() =>
        new("bills_portfolio_open_item_currency_mismatch", "allocations", "The open item has a different currency than the effect.");

    /// <summary>Gets the error of a missing stamp rule.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException StampRuleNotFound() => new("bills_portfolio_stamp_rule_not_found", "Stamp duty rule not found.", parameters: null);

    /// <summary>Gets the error of a change to a global rule.</summary>
    /// <returns>The error.</returns>
    public static ForbiddenAccessException GlobalRuleReadOnly() => new("bills_portfolio_global_rule_read_only", "The default rule is read-only: create a company rule.");

    /// <summary>Gets the error of an unknown posting role.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException UnknownRole() => new("bills_portfolio_unknown_account_role", "Unknown accounting role.", parameters: null);

    /// <summary>Gets the error of a move the state machine refuses.</summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The wanted status.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException IllegalTransition(string from, string to) =>
        new("bills_portfolio_illegal_transition", "status", "This status change is not allowed.", Parameters(("from", from), ("to", to)));

    /// <summary>Gets the error of the endorsement of a payable bill.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException OnlyReceivableEffects() =>
        new("bills_portfolio_only_receivable_effects", "status", "Only receivable effects can be endorsed.");

    /// <summary>Gets the error of open items that do not add up to the effect.</summary>
    /// <param name="effect">The amount of the effect.</param>
    /// <param name="offset">The sum of the items.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException EndorsementAmountMismatch(decimal effect, decimal offset) =>
        new("bills_portfolio_endorsement_amount_mismatch", "allocations", "The chosen open items must cover the amount of the effect.", Parameters(("effect", Money(effect)), ("offset", Money(offset))));

    /// <summary>Gets the error of an effect that settles through its bank list.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException SettleThroughList() =>
        new("bills_portfolio_settle_through_list", "status", "The effect is with the bank: collect it from the list.");

    /// <summary>Gets the error of a payment above the balance.</summary>
    /// <param name="balance">The balance.</param>
    /// <param name="payment">The payment.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PaymentExceedsBalance(decimal balance, decimal payment) =>
        new("bills_portfolio_payment_exceeds_balance", "partial_payment_amount", "The payment on account exceeds the balance to renew.", Parameters(("balance", Money(balance)), ("payment", Money(payment))));

    /// <summary>Gets the error of a renewal without a residual.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException RenewalNothingLeft() =>
        new("bills_portfolio_renewal_nothing_left", "partial_payment_amount", "Nothing is left to renew: collect or pay the effect.");

    /// <summary>Gets the error of a missing bank account.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException BankAccountRequired() =>
        new("bills_portfolio_bank_account_required", "bank_account_id", "Choose the bank account.");

    /// <summary>Gets the error of protest costs on a recall.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException RecallHasNoProtestCosts() =>
        new("bills_portfolio_recall_has_no_protest_costs", "protest_fees_amount", "A recall has no protest fees or default interest.");

    /// <summary>Gets the error of protest fees without a protest.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ProtestFeesRequireProtest() =>
        new("bills_portfolio_protest_fees_require_protest", "protest_fees_amount", "Protest fees are charged only with the protest.");

    /// <summary>Gets the error of a recovery move that is not allowed.</summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The wanted status.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException RecoveryNotAllowed(string from, string to) =>
        new("bills_portfolio_recovery_transition_not_allowed", "recovery_status", "This recovery status change is not allowed.", Parameters(("from", from), ("to", to)));

    /// <summary>Gets the error of a case without costs.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NothingToRecharge() =>
        new("bills_portfolio_nothing_to_recharge", "recovery_status", "There are no fees or interest to charge back.");

    /// <summary>Gets the error of the form of a cheque.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PrintOnlyBills() =>
        new("bills_portfolio_print_only_bills", "effect_type", "Only the form of the bills can be printed: cheques have no form.");

    /// <summary>Gets the error of a missing protest case.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException DossierNotFound() => new("bills_portfolio_dossier_not_found", "Case not found.", parameters: null);

    /// <summary>Gets the error of a missing scan.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException AttachmentNotFound() => new("bills_portfolio_attachment_not_found", "Scan not found.", parameters: null);

    /// <summary>Gets the error of a missing bank account.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException BankAccountNotFound() => new("bills_portfolio_bank_account_not_found", "Bank account not found.", parameters: null);

    /// <summary>Gets the error of a ceiling below what is already drawn.</summary>
    /// <param name="used">What is used.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CeilingBelowUtilization(decimal used) =>
        new("bills_portfolio_ceiling_below_utilization", "fido_castelletto_sbf_sconto", "The castelletto cannot go below what is used.", Parameters(("used", Money(used))));

    /// <summary>Gets the error of a list above the free castelletto.</summary>
    /// <param name="available">What is free.</param>
    /// <param name="requested">What the list draws.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CastellettoExceeded(decimal available, decimal requested) =>
        new("bills_portfolio_castelletto_exceeded", "company_bank_account_id", "The castelletto is too small.", Parameters(("available", Money(available)), ("requested", Money(requested))));

    /// <summary>Gets the error of a missing list.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException ListNotFound() => new("bills_portfolio_list_not_found", "List not found.", parameters: null);

    /// <summary>Gets the error of a change to a list that is no longer a draft.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ListNotDraft() => new("bills_portfolio_list_not_draft", "status", "The list is no longer a draft.");

    /// <summary>Gets the error of a list that is not with the bank.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ListNotPresented() => new("bills_portfolio_list_not_presented", "status", "The list is not presented to the bank.");

    /// <summary>Gets the error of the credit of a list that has none.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CreditNotApplicable() =>
        new("bills_portfolio_credit_not_applicable", "status", "This kind of list has no credit at the presentation.");

    /// <summary>Gets the error of a deposit settled before its value date.</summary>
    /// <param name="valueDate">The value date.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ValueDateNotReached(DateOnly valueDate) =>
        new("bills_portfolio_value_date_not_reached", "settled_at", "The value date has not come yet.", Parameters(("value_date", valueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))));

    /// <summary>Gets the error of a maturity without effects to collect.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NothingToSettle() => new("bills_portfolio_nothing_to_settle", "effect_ids", "No effect to collect.");

    /// <summary>Gets the error of an effect that left the bank.</summary>
    /// <param name="effect">The number of the effect.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException EffectNotWithBank(string effect) =>
        new("bills_portfolio_effect_not_with_bank", "effect_ids", "The effect is no longer with the bank.", Parameters(("effect", effect)));

    /// <summary>Gets the error of an effect that cannot be listed.</summary>
    /// <param name="effect">The number of the effect.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException EffectNotInPortfolio(string effect) =>
        new("bills_portfolio_effect_not_in_portfolio", "effect_ids", "The effect is not in the portfolio or is already in another list.", Parameters(("effect", effect)));

    /// <summary>Gets the error of an instrument a list does not take.</summary>
    /// <param name="effect">The number of the effect.</param>
    /// <param name="type">The instrument.</param>
    /// <param name="listType">The list type.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException EffectTypeNotAccepted(string effect, string type, string listType) =>
        new("bills_portfolio_effect_type_not_accepted", "effect_ids", "This instrument cannot go in this kind of list.", Parameters(("effect", effect), ("type", type), ("list_type", listType)));

    /// <summary>Gets the error of an effect reserved by another list.</summary>
    /// <param name="effect">The number of the effect.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException EffectInOtherList(string effect) =>
        new("bills_portfolio_effect_in_other_list", "effect_ids", "The effect is already in another list.", Parameters(("effect", effect)));

    /// <summary>Gets the error of an effect matured before the presentation.</summary>
    /// <param name="effect">The number of the effect.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException EffectAlreadyMatured(string effect) =>
        new("bills_portfolio_effect_already_matured", "effect_ids", "The effect has already matured at the presentation date.", Parameters(("effect", effect)));

    /// <summary>Gets the error of effects in more currencies.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException MixedCurrency() =>
        new("bills_portfolio_mixed_currency", "effect_ids", "The effects of a list must have the same currency.");

    private static string Money(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static Dictionary<string, object?> Parameters(params (string Name, object? Value)[] values) =>
        values.ToDictionary(v => v.Name, v => v.Value, StringComparer.Ordinal);
}
