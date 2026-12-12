// <copyright file="RibaErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// The business errors of the Ri.Ba. collections, worded like the Laravel "RibaService" exceptions.
/// </summary>
public static class RibaErrors
{
    /// <summary>The code of a batch that has no Ri.Ba. presentation.</summary>
    public const string BatchNotFoundCode = "treasury_riba_batch_not_found";

    /// <summary>The code of a missing receipt.</summary>
    public const string ReceiptNotFoundCode = "treasury_riba_receipt_not_found";

    /// <summary>The code of the download of a file that was not exported.</summary>
    public const string FileNotExportedCode = "treasury_riba_file_not_exported";

    /// <summary>The code of a bank account without an Italian IBAN.</summary>
    public const string BankNotItalianCode = "treasury_riba_bank_not_italian";

    /// <summary>The code of an invoice that Ri.Ba. cannot collect.</summary>
    public const string InvoiceNotCollectableCode = "treasury_riba_invoice_not_collectable";

    /// <summary>The code of a receipt above the open balance of its invoice.</summary>
    public const string AmountAboveOpenCode = "treasury_riba_amount_above_open";

    /// <summary>The code of a customer without a tax code or a full address.</summary>
    public const string DebtorIncompleteCode = "treasury_riba_debtor_incomplete";

    /// <summary>The code of a customer whose bank is unknown.</summary>
    public const string DebtorBankCode = "treasury_riba_debtor_bank";

    /// <summary>The code of a company without a tax code.</summary>
    public const string CreditorTaxCodeCode = "treasury_riba_creditor_tax_code";

    /// <summary>The code of the collection of a receipt that was not presented.</summary>
    public const string ReceiptNotPresentedCode = "treasury_riba_receipt_not_presented";

    /// <summary>The code of the insoluto of a receipt that is neither presented nor paid.</summary>
    public const string ReceiptNotUnpayableCode = "treasury_riba_receipt_not_unpayable";

    /// <summary>The batch has no Ri.Ba. presentation: it does not exist, or it is not a Ri.Ba. batch.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException BatchNotFound() => new(BatchNotFoundCode, "The Ri.Ba. batch does not exist.", parameters: null);

    /// <summary>The receipt does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ReceiptNotFound() => new(ReceiptNotFoundCode, "The Ri.Ba. receipt does not exist.", parameters: null);

    /// <summary>The file of the batch was not exported.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException FileNotExported() => new(FileNotExportedCode, "The Ri.Ba. file has not been exported yet.", parameters: null);

    /// <summary>The bank account has no Italian IBAN, so ABI, CAB and account number cannot be read.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException BankNotItalian() =>
        new(BankNotItalianCode, "bank_account_id", "Ri.Ba. needs a bank account with an Italian IBAN.");

    /// <summary>The invoice is a proforma, or has no customer.</summary>
    /// <param name="invoiceNumber">The number of the invoice.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException InvoiceNotCollectable(string invoiceNumber) =>
        new(InvoiceNotCollectableCode, "receipts", $"Invoice {invoiceNumber} cannot be collected by Ri.Ba.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = invoiceNumber });

    /// <summary>The amount is zero, or more than the invoice still has open once the other receipts are counted.</summary>
    /// <param name="invoiceNumber">The number of the invoice.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException AmountAboveOpen(string invoiceNumber) =>
        new(AmountAboveOpenCode, "receipts", $"The Ri.Ba. amount of invoice {invoiceNumber} is above its open balance.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = invoiceNumber });

    /// <summary>The customer lacks a tax code or a full address.</summary>
    /// <param name="invoiceNumber">The number of the invoice.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DebtorIncomplete(string invoiceNumber) =>
        new(DebtorIncompleteCode, "receipts", $"The customer of invoice {invoiceNumber} needs a tax code and a full address for Ri.Ba.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = invoiceNumber });

    /// <summary>The ABI and CAB of the bank of the customer are neither sent nor derivable from an Italian IBAN.</summary>
    /// <param name="name">The name of the customer.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DebtorBank(string name) =>
        new(DebtorBankCode, "receipts", $"State the ABI and CAB of the bank of {name}.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["name"] = name });

    /// <summary>The company has neither a VAT number nor a fiscal code.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException CreditorTaxCode() =>
        new(CreditorTaxCodeCode, "status", "The company needs a VAT number or a fiscal code to issue Ri.Ba. receipts.");

    /// <summary>Only a presented receipt can be collected.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ReceiptNotPresented() =>
        new(ReceiptNotPresentedCode, "status", "Only a presented receipt can be marked as paid.");

    /// <summary>Only a presented or a paid receipt can become unpaid.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ReceiptNotUnpayable() =>
        new(ReceiptNotUnpayableCode, "status", "Only a presented or paid receipt can become unpaid.");
}
