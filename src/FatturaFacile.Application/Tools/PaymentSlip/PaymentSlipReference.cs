// <copyright file="PaymentSlipReference.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Domain.Banking;

namespace FatturaFacile.Application.Tools.PaymentSlip;

/// <summary>
/// The reference of a payment slip: what was entered is taken as a finished reference when it is one, turned into one when
/// it is a customer or invoice number, and refused otherwise. Nothing is dropped without saying.
/// </summary>
/// <param name="Type">"QRR", "SCOR" or "NON".</param>
/// <param name="Value">The reference without spaces.</param>
/// <param name="Issue">Why there is none, see <see cref="PaymentSlipIssues"/>.</param>
public sealed partial record PaymentSlipReference(string Type, string Value, string? Issue)
{
    private const int QrReferenceLength = 27;
    private const int CreditorCoreLength = 21;
    private const string Separators = "-/._";

    [GeneratedRegex(@"^RF[0-9]{2}[A-Z0-9]{1,21}\z", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CreditorPattern { get; }

    /// <summary>Decides the reference.</summary>
    /// <param name="entered">What was entered.</param>
    /// <param name="automatic">The digits to use for a QR reference when nothing was entered.</param>
    /// <param name="qrAccount">Whether the account is a QR-IBAN, which takes a QR reference only.</param>
    /// <returns>The reference, or why there is none.</returns>
    public static PaymentSlipReference For(string? entered, string? automatic, bool qrAccount)
    {
        var value = string.Concat((entered ?? string.Empty).Where(c => !char.IsWhiteSpace(c))).ToUpperInvariant();
        var digits = value.Length > 0 ? value : automatic ?? string.Empty;
        return qrAccount ? Qr(digits) : Creditor(value);
    }

    private static PaymentSlipReference Qr(string digits)
    {
        const string type = QrBillReferenceTypes.QrReference;
        return digits switch
        {
            "" => Refused(type, PaymentSlipIssues.ReferenceMissing),
            _ when !digits.All(char.IsAsciiDigit) => Refused(type, PaymentSlipIssues.ReferenceDigitsOnly),
            { Length: < QrReferenceLength } => new PaymentSlipReference(type, SwissPaymentReference.CreateQrReference(digits), Issue: null),
            _ when SwissPaymentReference.IsValidQrReference(digits) => new PaymentSlipReference(type, digits, Issue: null),
            _ => Refused(type, PaymentSlipIssues.ReferenceInvalid),
        };
    }

    private static PaymentSlipReference Creditor(string value)
    {
        const string type = QrBillReferenceTypes.CreditorReference;
        if (value.Length == 0)
        {
            return new PaymentSlipReference(QrBillReferenceTypes.None, string.Empty, Issue: null);
        }

        if (CreditorPattern.IsMatch(value))
        {
            return SwissPaymentReference.IsValidCreditorReference(value)
                ? new PaymentSlipReference(type, value, Issue: null)
                : Refused(type, PaymentSlipIssues.ReferenceInvalid);
        }

        if (SwissPaymentReference.IsValidQrReference(value))
        {
            return Refused(type, PaymentSlipIssues.ReferenceNeedsQrIban);
        }

        if (!value.All(c => char.IsAsciiLetterOrDigit(c) || Separators.Contains(c, StringComparison.Ordinal)) || !value.Any(char.IsAsciiLetterOrDigit))
        {
            return Refused(type, PaymentSlipIssues.ReferenceInvalid);
        }

        var core = string.Concat(value.Where(char.IsAsciiLetterOrDigit));
        return core.Length > CreditorCoreLength
            ? Refused(type, PaymentSlipIssues.ReferenceTooLong)
            : new PaymentSlipReference(type, SwissPaymentReference.CreateCreditorReference(core), Issue: null);
    }

    private static PaymentSlipReference Refused(string type, string issue) => new(type, string.Empty, issue);
}
