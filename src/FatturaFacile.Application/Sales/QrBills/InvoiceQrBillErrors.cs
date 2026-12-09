// <copyright file="InvoiceQrBillErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Sales.QrBills;

/// <summary>
/// Why the data of an invoice cannot produce a Swiss QR-bill (422, Laravel "QrBillGenerationException").
/// </summary>
public static class InvoiceQrBillErrors
{
    /// <summary>The currency is neither CHF nor EUR.</summary>
    public const string InvalidCurrency = "qr_bill_invalid_currency";

    /// <summary>Nothing is left to pay.</summary>
    public const string InvalidAmount = "qr_bill_invalid_amount";

    /// <summary>The company has no account.</summary>
    public const string MissingCreditorIban = "qr_bill_missing_creditor_iban";

    /// <summary>No account of the company is a Swiss or Liechtenstein IBAN.</summary>
    public const string InvalidCreditorIban = "qr_bill_invalid_creditor_iban";

    /// <summary>The address of the company is incomplete.</summary>
    public const string MissingCreditorAddress = "qr_bill_missing_creditor_address";

    /// <summary>The stored reference is not valid.</summary>
    public const string InvalidReference = "qr_bill_invalid_reference";

    /// <summary>The stored reference does not go with the accounts.</summary>
    public const string ReferenceMismatch = "qr_bill_reference_mismatch";

    /// <summary>The data breaks the SIX specification.</summary>
    public const string ValidationFailed = "qr_bill_validation_failed";

    /// <summary>
    /// Builds the exception of a reason.
    /// </summary>
    /// <param name="code">One of the codes of this class.</param>
    /// <param name="violations">The violations of the specification, when any.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException Because(string code, IReadOnlyList<string>? violations = null)
    {
        var message = code switch
        {
            InvalidCurrency => "The Swiss QR-bill only supports CHF and EUR invoices.",
            InvalidAmount => "There is no outstanding amount to pay.",
            MissingCreditorIban => "No IBAN or QR-IBAN is configured for the issuing company.",
            InvalidCreditorIban => "The creditor needs a valid Swiss or Liechtenstein IBAN or QR-IBAN.",
            MissingCreditorAddress => "The issuing company address is incomplete: street, postal code and city are required.",
            InvalidReference => "The payment reference is not a valid QR reference or creditor reference.",
            ReferenceMismatch => "The payment reference does not match the configured account.",
            _ => "The QR-bill data does not meet the SIX specification.",
        };
        return violations is null
            ? new BusinessRuleViolationException(code, message)
            : new BusinessRuleViolationException(code, message, new Dictionary<string, object?>(StringComparer.Ordinal) { ["violations"] = violations });
    }
}
