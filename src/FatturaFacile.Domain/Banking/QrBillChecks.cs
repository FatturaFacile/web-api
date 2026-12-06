// <copyright file="QrBillChecks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Domain.Banking;

/// <summary>
/// The payment reference rules of the Swiss QR-bill (SIX Swiss Payment Standards; Laravel "QrBillGeneratorService"): the QR
/// reference with its modulo 10 recursive check digit, the ISO 11649 creditor reference, and the rule that pairs an account
/// with a reference type.
/// </summary>
public static partial class QrBillChecks
{
    private const int QrReferenceLength = 27;
    private const int Modulus = 97;
    private const string MismatchCode = "reference_mismatch";

    private static readonly int[] Mod10Table = [0, 9, 4, 6, 8, 2, 7, 1, 3, 5];

    [GeneratedRegex(@"^RF[0-9]{2}[0-9A-Z]{1,21}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CreditorReferencePattern { get; }

    [GeneratedRegex(@"^(CH|LI)", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SwissAccountPattern { get; }

    /// <summary>
    /// Calculates the modulo 10 recursive check digit of a number (the non-digit characters are ignored).
    /// </summary>
    /// <param name="input">The number.</param>
    /// <returns>The check digit.</returns>
    public static int Mod10RecursiveCheckDigit(string input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var carry = 0;
        foreach (var character in input.Where(char.IsAsciiDigit))
        {
            carry = Mod10Table[(carry + (character - '0')) % 10];
        }

        return (10 - carry) % 10;
    }

    /// <summary>
    /// Validates a 27-digit QR reference against its modulo 10 check digit.
    /// </summary>
    /// <param name="reference">The reference (spaces are ignored).</param>
    /// <returns><see langword="true"/> when the reference is valid.</returns>
    public static bool IsValidQrReference(string? reference)
    {
        var clean = Strip(reference);
        return clean.Length == QrReferenceLength
            && clean.All(char.IsAsciiDigit)
            && Mod10RecursiveCheckDigit(clean[..(QrReferenceLength - 1)]) == clean[QrReferenceLength - 1] - '0';
    }

    /// <summary>
    /// Validates an ISO 11649 creditor reference ("RF", two check digits and up to 21 alphanumerics) with modulo 97-10.
    /// </summary>
    /// <param name="reference">The reference (spaces are ignored).</param>
    /// <returns><see langword="true"/> when the reference is valid.</returns>
    public static bool IsValidCreditorReference(string? reference)
    {
        var clean = Strip(reference).ToUpperInvariant();
        return CreditorReferencePattern.IsMatch(clean) && Mod97(string.Concat(clean.AsSpan(4), clean.AsSpan(0, 4))) == 1;
    }

    /// <summary>
    /// Checks that an account and a payment reference belong together: a QR-IBAN requires a QR reference, any other account a
    /// creditor reference or none.
    /// </summary>
    /// <param name="iban">The creditor account.</param>
    /// <param name="reference">The payment reference, or <see langword="null"/>.</param>
    /// <returns>The reference type, the normalized reference and the errors found.</returns>
    public static QrBillReferenceCheck CheckReference(string? iban, string? reference)
    {
        var account = IbanChecks.Normalize(iban);
        var normalized = Strip(reference).ToUpperInvariant();
        var isQrIban = IbanChecks.IsValidQrIban(account);
        var errors = new List<string>();

        if (!SwissAccountPattern.IsMatch(account) || !IbanChecks.IsChecksumValid(account))
        {
            errors.Add("invalid_creditor_iban");
        }

        var type = ReferenceTypeOf(normalized);
        var referenceError = type switch
        {
            QrBillReferenceTypes.QrReference => ReferenceError(IsValidQrReference(normalized), !isQrIban),
            QrBillReferenceTypes.CreditorReference => ReferenceError(IsValidCreditorReference(normalized), isQrIban),
            _ => isQrIban ? MismatchCode : null,
        };
        if (referenceError is not null)
        {
            errors.Add(referenceError);
        }

        return new QrBillReferenceCheck(type, normalized.Length == 0 ? null : normalized, errors);
    }

    private static string ReferenceTypeOf(string normalized) => normalized switch
    {
        { Length: 0 } => QrBillReferenceTypes.None,
        _ when normalized.All(char.IsAsciiDigit) => QrBillReferenceTypes.QrReference,
        _ => QrBillReferenceTypes.CreditorReference,
    };

    private static string? ReferenceError(bool isValid, bool mismatch) => (isValid, mismatch) switch
    {
        (false, _) => "invalid_reference",
        (true, true) => MismatchCode,
        _ => null,
    };

    private static string Strip(string? value) => value is null ? string.Empty : string.Concat(value.Where(c => !char.IsWhiteSpace(c)));

    private static int Mod97(string rearranged)
    {
        var remainder = 0;
        foreach (var character in rearranged)
        {
            var value = char.IsAsciiDigit(character) ? character - '0' : character - 'A' + 10;
            remainder = value > 9 ? ((remainder * 100) + value) % Modulus : ((remainder * 10) + value) % Modulus;
        }

        return remainder;
    }
}
