// <copyright file="BillingReference.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Application.Tools.PaymentSlip;
using FatturaFacile.Domain.Banking;

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>
/// The payment reference of an invoice: the one entered, or one made of the letters and digits of the invoice number.
/// Nothing is left out to make it fit, so that two numbers cannot end up with the same reference.
/// </summary>
public static class BillingReference
{
    private const int CreditorCoreLength = 21;

    /// <summary>Decides the reference.</summary>
    /// <param name="entered">The reference entered, if any.</param>
    /// <param name="number">The invoice number.</param>
    /// <param name="qrAccount">Whether the account is a QR-IBAN, which takes a QR reference only.</param>
    /// <returns>The reference, or why there is none.</returns>
    public static PaymentSlipReference For(string? entered, string number, bool qrAccount)
    {
        ArgumentNullException.ThrowIfNull(number);
        if (!string.IsNullOrWhiteSpace(entered))
        {
            return PaymentSlipReference.For(entered, automatic: null, qrAccount);
        }

        var core = string.Concat(number.Where(char.IsAsciiLetterOrDigit)).ToUpperInvariant();
        if (core.Length == 0)
        {
            return new PaymentSlipReference(QrBillReferenceTypes.None, string.Empty, Issue: null);
        }

        if (qrAccount)
        {
            return core.All(char.IsAsciiDigit)
                ? PaymentSlipReference.For(core, automatic: null, qrAccount: true)
                : new PaymentSlipReference(QrBillReferenceTypes.QrReference, string.Empty, BillingIssues.NumberNeedsReference);
        }

        const string type = QrBillReferenceTypes.CreditorReference;
        return core.Length > CreditorCoreLength
            ? new PaymentSlipReference(type, string.Empty, PaymentSlipIssues.ReferenceTooLong)
            : new PaymentSlipReference(type, SwissPaymentReference.CreateCreditorReference(core), Issue: null);
    }
}
