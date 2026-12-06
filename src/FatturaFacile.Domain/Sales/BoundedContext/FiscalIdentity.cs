// <copyright file="FiscalIdentity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// The normalized and verified fiscal identity of a customer dossier (Laravel "FiscalIdentity"): Swiss UID, Italian Partita IVA,
/// codice fiscale, SDI recipient code, PEC address and Swiss QR-IBAN.
/// </summary>
/// <param name="Country">The upper-case ISO country code.</param>
/// <param name="UidNumber">The Swiss UID ("CHE-123.456.789").</param>
/// <param name="VatNumber">The VAT number without spaces.</param>
/// <param name="FiscalCode">The Italian codice fiscale.</param>
/// <param name="SdiCode">The SDI recipient code.</param>
/// <param name="PecEmail">The PEC address.</param>
/// <param name="QrIban">The Swiss QR-IBAN without spaces.</param>
public sealed partial record FiscalIdentity(
    string Country,
    string? UidNumber,
    string? VatNumber,
    string? FiscalCode,
    string? SdiCode,
    string? PecEmail,
    string? QrIban)
{
    /// <summary>
    /// The code of the refusal of an invalid fiscal identity.
    /// </summary>
    public const string InvalidCode = "invalid_fiscal_identity";

    private const int UidDigits = 9;
    private const int QrIidMin = 30000;
    private const int QrIidMax = 31999;
    private const int QrReferenceBodyLength = 26;

    private static readonly int[] CheckTable = [0, 9, 4, 6, 8, 2, 7, 1, 3, 5];

    [GeneratedRegex(@"\s+", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex WhitespacePattern { get; }

    [GeneratedRegex(@"^CHE-\d{3}\.\d{3}\.\d{3}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex UidPattern { get; }

    [GeneratedRegex(@"^[A-Z]{6}\d{2}[A-Z]\d{2}[A-Z]\d{3}[A-Z]$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex PersonFiscalCodePattern { get; }

    [GeneratedRegex(@"^\d{11}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CompanyFiscalCodePattern { get; }

    [GeneratedRegex(@"^[A-Z0-9]{7}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SdiPattern { get; }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex EmailPattern { get; }

    [GeneratedRegex(@"^(?:CH|LI)\d{2}(?<iid>\d{5})[A-Z0-9]{12}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex QrIbanPattern { get; }

    /// <summary>
    /// Normalizes and verifies the fiscal fields of a dossier; blank fields are left out.
    /// </summary>
    /// <param name="country">The country code; Switzerland ("CH") when blank.</param>
    /// <param name="uidNumber">The Swiss UID.</param>
    /// <param name="vatNumber">The VAT number.</param>
    /// <param name="fiscalCode">The codice fiscale.</param>
    /// <param name="sdiCode">The SDI recipient code.</param>
    /// <param name="pecEmail">The PEC address.</param>
    /// <param name="qrIban">The Swiss QR-IBAN.</param>
    /// <returns>The identity.</returns>
    /// <exception cref="BusinessRuleViolationException">A field has an invalid format or check digit.</exception>
    public static FiscalIdentity Create(string? country, string? uidNumber, string? vatNumber, string? fiscalCode, string? sdiCode, string? pecEmail, string? qrIban)
    {
        var upperCountry = string.IsNullOrWhiteSpace(country) ? FiscalIdentifiers.Switzerland : country.Trim().ToUpperInvariant();
        var uid = string.IsNullOrWhiteSpace(uidNumber) ? null : NormalizeUid(uidNumber);
        var vat = string.IsNullOrWhiteSpace(vatNumber) ? null : WhitespacePattern.Replace(vatNumber, string.Empty).ToUpperInvariant();
        var code = string.IsNullOrWhiteSpace(fiscalCode) ? null : fiscalCode.Trim().ToUpperInvariant();
        var sdi = string.IsNullOrWhiteSpace(sdiCode) ? null : sdiCode.Trim().ToUpperInvariant();
        var pec = string.IsNullOrWhiteSpace(pecEmail) ? null : pecEmail.Trim().ToLowerInvariant();
        var iban = string.IsNullOrWhiteSpace(qrIban) ? null : WhitespacePattern.Replace(qrIban, string.Empty).ToUpperInvariant();

        Require(uid is null || IsValidSwissUid(uid), $"Invalid Swiss UID format [{uid}]. Expected CHE-xxx.xxx.xxx.");
        Require(vat is null || !string.Equals(upperCountry, FiscalIdentifiers.Italy, StringComparison.Ordinal) || FiscalIdentifiers.IsValidItalianVat(vat), $"Invalid Italian Partita IVA [{vat}].");
        Require(code is null || IsValidItalianFiscalCode(code), $"Invalid Italian codice fiscale [{code}].");
        Require(sdi is null || SdiPattern.IsMatch(sdi), $"Invalid SDI recipient code [{sdi}]. Must be 7 alphanumeric characters.");
        Require(pec is null || EmailPattern.IsMatch(pec), $"Invalid PEC email [{pec}].");
        Require(iban is null || IsValidSwissQrIban(iban), $"Invalid Swiss QR-IBAN [{iban}].");
        return new FiscalIdentity(upperCountry, uid, vat, code, sdi, pec, iban);
    }

    /// <summary>
    /// Rewrites a Swiss UID as "CHE-123.456.789" when it starts with CHE and holds its nine digits.
    /// </summary>
    /// <param name="raw">The UID as typed.</param>
    /// <returns>The normalized UID, or the trimmed upper-case text when it cannot be normalized.</returns>
    public static string NormalizeUid(string raw)
    {
        ArgumentNullException.ThrowIfNull(raw);
        var clean = new string([.. raw.ToUpperInvariant().Where(char.IsAsciiLetterOrDigit)]);
        if (clean.StartsWith("CHE", StringComparison.Ordinal) && clean.Length >= 3 + UidDigits)
        {
            var digits = clean.Substring(3, UidDigits);
            return $"CHE-{digits[..3]}.{digits.Substring(3, 3)}.{digits.Substring(6, 3)}";
        }

        return raw.Trim().ToUpperInvariant();
    }

    /// <summary>
    /// Verifies a normalized Swiss UID: the format "CHE-123.456.789" and its modulo 11 check digit.
    /// </summary>
    /// <param name="uid">The normalized UID.</param>
    /// <returns><see langword="true"/> when the UID is valid.</returns>
    public static bool IsValidSwissUid(string uid)
    {
        ArgumentNullException.ThrowIfNull(uid);
        return UidPattern.IsMatch(uid) && FiscalIdentifiers.IsValidSwissUid(uid.Replace("-", string.Empty, StringComparison.Ordinal).Replace(".", string.Empty, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies the shape of an Italian codice fiscale (sixteen characters for a person, eleven digits for a company).
    /// </summary>
    /// <param name="fiscalCode">The upper-case codice fiscale.</param>
    /// <returns><see langword="true"/> when the shape is valid.</returns>
    public static bool IsValidItalianFiscalCode(string fiscalCode)
    {
        ArgumentNullException.ThrowIfNull(fiscalCode);
        return PersonFiscalCodePattern.IsMatch(fiscalCode) || CompanyFiscalCodePattern.IsMatch(fiscalCode);
    }

    /// <summary>
    /// Verifies the structure of a Swiss QR-IBAN: country CH or LI and an institution identifier from 30000 to 31999.
    /// </summary>
    /// <param name="iban">The IBAN without spaces.</param>
    /// <returns><see langword="true"/> when the structure is valid.</returns>
    public static bool IsValidSwissQrIban(string iban)
    {
        ArgumentNullException.ThrowIfNull(iban);
        var match = QrIbanPattern.Match(iban);
        return match.Success
            && int.Parse(match.Groups["iid"].Value, CultureInfo.InvariantCulture) is >= QrIidMin and <= QrIidMax;
    }

    /// <summary>
    /// Builds a 27-digit Swiss QR reference: the digits of the seed, left padded to 26, and the recursive modulo 10 check digit.
    /// </summary>
    /// <param name="seedNumeric">The seed; its digits are used.</param>
    /// <returns>The QR reference.</returns>
    public static string BuildSwissQrReference(string seedNumeric)
    {
        ArgumentNullException.ThrowIfNull(seedNumeric);
        var digits = new string([.. seedNumeric.Where(char.IsAsciiDigit)]);
        var body = (digits.Length == 0 ? "1" : digits[..Math.Min(digits.Length, QrReferenceBodyLength)]).PadLeft(QrReferenceBodyLength, '0');
        var carry = 0;
        foreach (var digit in body)
        {
            carry = CheckTable[(carry + (digit - '0')) % CheckTable.Length];
        }

        var builder = new StringBuilder(body);
        _ = builder.Append(((10 - carry) % 10).ToString(CultureInfo.InvariantCulture));
        return builder.ToString();
    }

    private static void Require(bool valid, string message)
    {
        if (!valid)
        {
            throw new BusinessRuleViolationException(InvalidCode, message);
        }
    }
}
