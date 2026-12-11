// <copyright file="DownPaymentErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The errors of the down payments module (Laravel "DownPaymentException" and the "down_payments.errors" dictionary): every code is the
/// key "problems.&lt;code&gt;" of the translations.
/// </summary>
public static class DownPaymentErrors
{
    /// <summary>The code of an advance that no longer fits what is left of the order.</summary>
    public const string AdvanceExceedsResidualCode = "down_payments_advance_exceeds_residual";

    /// <summary>The code of a chain that does not exist.</summary>
    public const string ChainNotFoundCode = "down_payments_chain_not_found";

    /// <summary>The code of a source document that does not exist.</summary>
    public const string SourceNotFoundCode = "down_payments_source_not_found";

    /// <summary>The code of a source that already has a chain.</summary>
    public const string ChainExistsForSourceCode = "down_payments_chain_exists_for_source";

    /// <summary>Gets the error of a chain that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException ChainNotFound() => new(ChainNotFoundCode, "The down-payment chain does not exist.", parameters: null);

    /// <summary>Gets the error of an installment that is not part of the chain.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException InstallmentNotFound() => new("down_payments_installment_not_found", "The installment does not exist in the chain.", parameters: null);

    /// <summary>Gets the error of a deposit that is not part of the chain.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException DepositNotFound() => new("down_payments_deposit_not_found", "The deposit does not exist in the chain.", parameters: null);

    /// <summary>Gets the error of a link that is not part of the chain.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException LinkNotFound() => new("down_payments_link_not_found", "The document does not exist in the chain.", parameters: null);

    /// <summary>Gets the error of a source document that does not exist in the active company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException SourceNotFound() => new(SourceNotFoundCode, "The source document does not exist in the active company.", parameters: null);

    /// <summary>Gets the error of a source that already has a chain.</summary>
    /// <returns>The exception (HTTP 409).</returns>
    public static ConflictException ChainExistsForSource() => new(ChainExistsForSourceCode, "The source document already has a down-payment chain.");

    /// <summary>Gets the error of a source with nothing to bill.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException SourceHasNothingToBill() => Rule("source_has_nothing_to_bill", "source_id", "The source document has no amount to bill.");

    /// <summary>Gets the error of a contract source without a customer.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException ContractRequiresCustomer() => Rule("contract_requires_customer", "contract.customer_id", "A contract source needs the customer.");

    /// <summary>Gets the error of a customer that does not exist in the active company.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException CustomerNotFound() => Rule("customer_not_found", "customer_id", "The customer does not exist in the active company.");

    /// <summary>Gets the error of a chain that issued documents or deposits and cannot be cancelled.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException ChainHasDocuments() => Rule("chain_has_documents", "chain", "A chain that issued documents or deposits cannot be cancelled.");

    /// <summary>Gets the error of a closed chain.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException ChainClosed() => Rule("chain_closed", "chain", "The chain is closed: no more documents can be issued.");

    /// <summary>Gets the error of a chain settled already.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException ChainAlreadySettled() => Rule("chain_already_settled", "chain", "The chain was already settled by its final invoice.");

    /// <summary>Gets the error of a plan without installments.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException PlanRequiresInstallments() => Rule("plan_requires_installments", "installments", "The plan needs at least one installment.");

    /// <summary>Gets the error of an unknown plan template.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException PlanTemplateUnknown() => Rule("plan_template_unknown", "template", "The plan template does not exist.");

    /// <summary>Gets the error of a plan that states more than the contract holds.</summary>
    /// <param name="contractGross">The gross of the contract.</param>
    /// <param name="sequence">The installment that does not fit, if any.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException PlanExceedsContract(decimal contractGross, int? sequence = null) =>
        Rule("plan_exceeds_contract", "installments", $"The plan states more than the contract total of {Money(contractGross)}.", ("contract_gross", Money(contractGross)), ("sequence", sequence?.ToString(CultureInfo.InvariantCulture)));

    /// <summary>Gets the error of an installment with an instrument that does not exist.</summary>
    /// <param name="sequence">The installment.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException InstallmentInvalidInstrument(int sequence) => Sequenced("installment_invalid_instrument", "instrument_type", sequence, $"The instrument of installment {sequence.ToString(CultureInfo.InvariantCulture)} is not valid.");

    /// <summary>Gets the error of an installment with a calculation mode that does not exist.</summary>
    /// <param name="sequence">The installment.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException InstallmentInvalidMode(int sequence) => Sequenced("installment_invalid_mode", "calculation_mode", sequence, $"The calculation mode of installment {sequence.ToString(CultureInfo.InvariantCulture)} is not valid.");

    /// <summary>Gets the error of an installment with a trigger that does not exist.</summary>
    /// <param name="sequence">The installment.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException InstallmentInvalidTrigger(int sequence) => Sequenced("installment_invalid_trigger", "trigger_type", sequence, $"The trigger of installment {sequence.ToString(CultureInfo.InvariantCulture)} is not valid.");

    /// <summary>Gets the error of an installment with an amount or percentage that is not valid.</summary>
    /// <param name="sequence">The installment.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException InstallmentInvalidAmount(int sequence) => Sequenced("installment_invalid_amount", "amount", sequence, $"The amount or percentage of installment {sequence.ToString(CultureInfo.InvariantCulture)} is not valid.");

    /// <summary>Gets the error of an installment that is not planned any more.</summary>
    /// <param name="status">The status of the installment.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException InstallmentNotPlanned(string status) =>
        Rule("installment_not_planned", "installment", $"The installment is \"{status}\": it cannot be emitted.", ("status", status));

    /// <summary>Gets the error of an advance that exceeds what is left of the order.</summary>
    /// <param name="sequence">The installment, or 0 when none.</param>
    /// <param name="residualNet">The net left.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException AdvanceExceedsResidual(int sequence, decimal residualNet) =>
        Rule("advance_exceeds_residual", "amount", $"The advance exceeds what is left of the order (net {Money(residualNet)}).", ("sequence", sequence.ToString(CultureInfo.InvariantCulture)), ("residual_net", Money(residualNet)));

    /// <summary>Gets the error of an advance invoice without a line at the VAT rate to deduct.</summary>
    /// <param name="invoice">The number of the advance invoice.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException AdvanceLineMissing(string invoice) =>
        Rule("advance_line_missing", "chain", $"The advance invoice {invoice} has no line at the VAT rate to deduct.", ("invoice", invoice));

    /// <summary>Gets the error of an advance that cannot be credited in its status.</summary>
    /// <param name="status">The status of the advance.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException AdvanceNotCreditable(string status) =>
        Rule("advance_not_creditable", "link", $"The advance is \"{status}\": it cannot be credited.", ("status", status));

    /// <summary>Gets the error of a document that is not a pro-forma advance request.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException LinkNotAProforma() => Rule("link_not_a_proforma", "link", "The document is not a pro-forma advance request.");

    /// <summary>Gets the error of a document that is not an advance invoice.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException LinkNotAnAdvance() => Rule("link_not_an_advance", "link", "The document is not an advance invoice.");

    /// <summary>Gets the error of a pro-forma request that is not open any more.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException ProformaNotOpen() => Rule("proforma_not_open", "link", "The pro-forma advance request is no longer open.");

    /// <summary>Gets the error of a deposit with an amount that is not positive.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException DepositAmountInvalid() => Rule("deposit_amount_invalid", "amount", "The amount of the deposit must be greater than zero.");

    /// <summary>Gets the error of a deposit whose payment was recorded already.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException DepositAlreadyCollected() => Rule("deposit_already_collected", "deposit", "The payment of the deposit was already recorded.");

    /// <summary>Gets the error of a deposit that is not held.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException DepositNotHeld() => Rule("deposit_not_held", "deposit", "The deposit is not held: it cannot be resolved.");

    /// <summary>Gets the error of a deposit that does not split exactly over the VAT rates of the order.</summary>
    /// <param name="amount">The amount of the deposit.</param>
    /// <param name="attainable">The nearest amount.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException DepositVatSplitNotExact(decimal amount, decimal attainable) =>
        Rule("deposit_vat_split_not_exact", "deposit", $"The deposit of {Money(amount)} cannot be split exactly over the VAT rates of the order (nearest amount {Money(attainable)}).", ("amount", Money(amount)), ("attainable", Money(attainable)));

    /// <summary>Gets the error of a double refund of a deposit that is not earnest money.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException DoubleRefundOnlyForEarnestMoney() =>
        Rule("double_refund_only_for_earnest_money", "refund_mode", "Only earnest money can be refunded in double (Art. 1385 c.c.).");

    /// <summary>Gets the error of a credit note mode that does not exist.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException CreditModeInvalid() => Rule("credit_mode_invalid", "mode", "The credit note mode is not valid.");

    /// <summary>Gets the error of a credit note with an amount that is not positive.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException CreditAmountInvalid() => Rule("credit_amount_invalid", "amount", "The amount of the credit note must be greater than zero.");

    /// <summary>Gets the error of a credit line at a VAT rate the advance does not have.</summary>
    /// <param name="vatRate">The rate.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException CreditLineInvalid(decimal vatRate) =>
        Rule("credit_line_invalid", "lines", $"The VAT line {Money(vatRate)} does not belong to the advance invoice.", ("vat_rate", Money(vatRate)));

    /// <summary>Gets the error of an advance with nothing left to credit.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException CreditNothingOpen() => Rule("credit_nothing_open", "mode", "Nothing is left of the advance invoice to credit.");

    /// <summary>Gets the error of a credit that exceeds what is left of the advance.</summary>
    /// <param name="residual">The gross left.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException CreditExceedsAdvance(decimal residual) =>
        Rule("credit_exceeds_advance", "amount", $"The credit exceeds what is left of the advance invoice ({Money(residual)}).", ("residual", Money(residual)));

    /// <summary>Gets the error of a settlement with pro-forma requests still open.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException OpenProformas() => Rule("open_proformas", "chain", "Pro-forma advance requests are still open: convert or cancel them first.");

    /// <summary>Gets the error of a settlement with earnest money still held.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException HeldEarnestMoney() =>
        Rule("held_earnest_money", "chain", "Earnest money is still held: impute it to the price, forfeit it or refund it first.");

    /// <summary>Gets the error of a settlement of a source with nothing left to bill.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException NothingLeftToSettle() => Rule("nothing_left_to_settle", "chain", "There is nothing left to bill on the source document.");

    /// <summary>Formats an amount as the messages print it.</summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The amount with two decimals.</returns>
    public static string Money(decimal amount) => amount.ToString("0.00", CultureInfo.InvariantCulture);

    private static FieldRuleViolationException Sequenced(string code, string field, int sequence, string message) =>
        Rule(code, field, message, ("sequence", sequence.ToString(CultureInfo.InvariantCulture)));

    private static FieldRuleViolationException Rule(string code, string field, string message, params (string Name, string? Value)[] parameters)
    {
        var values = new Dictionary<string, object?>(StringComparer.Ordinal);
        foreach (var (name, value) in parameters)
        {
            values[name] = value;
        }

        return new FieldRuleViolationException("down_payments_" + code, field, message, values);
    }
}
