// <copyright file="PagoPaCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.PagoPa;

/// <summary>
/// The codes of a pagoPA notice (Laravel "PagoPaNoticeService").
/// <list type="bullet">
/// <item>IUV (unique payment identifier), 13 digits: an 11-digit progressive number, zero padded, followed by 2 check digits, the number modulo 93.</item>
/// <item>Notice code (numero avviso), 18 digits: the auxiliary digit "3", the application code "02", the 13-digit IUV and 2 check digits, the 16 preceding digits modulo 93.</item>
/// <item>QR payload: the fields PAGOPA, 002, notice code, creditor fiscal code and amount in cents, joined by a vertical bar.</item>
/// </list>
/// </summary>
public static class PagoPaCodes
{
    /// <summary>The auxiliary digit of the notice code.</summary>
    public const string AuxiliaryDigit = "3";

    /// <summary>The application code of the notice code.</summary>
    public const string ApplicationCode = "02";

    private const int Modulus = 93;
    private const int SequenceDigits = 11;

    /// <summary>
    /// Builds the 13-digit IUV of a progressive number: 11 digits plus 2 check digits.
    /// </summary>
    /// <param name="sequence">The progressive number.</param>
    /// <returns>The IUV.</returns>
    public static string BuildIuv(long sequence)
    {
        var reference = sequence.ToString(CultureInfo.InvariantCulture).PadLeft(SequenceDigits, '0');
        return reference + CheckDigits(reference);
    }

    /// <summary>
    /// Builds the 18-digit notice code of an IUV: auxiliary digit, application code, IUV and 2 check digits.
    /// </summary>
    /// <param name="iuv">The IUV.</param>
    /// <returns>The notice code.</returns>
    public static string BuildNoticeCode(string iuv)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(iuv);
        var body = AuxiliaryDigit + ApplicationCode + iuv;
        return body + CheckDigits(body);
    }

    /// <summary>
    /// Converts an amount to cents.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The cents.</returns>
    public static long AmountInCents(decimal amount) => (long)Math.Round(amount * 100m, 0, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Builds the string encoded in the QR code printed on a notice.
    /// </summary>
    /// <param name="notice">The notice.</param>
    /// <returns>The payload.</returns>
    public static string QrPayload(PagoPaPaymentNotice notice)
    {
        ArgumentNullException.ThrowIfNull(notice);
        return string.Join('|', "PAGOPA", "002", notice.NoticeCode, notice.CreditorFiscalCode, AmountInCents(notice.Amount).ToString(CultureInfo.InvariantCulture));
    }

    private static string CheckDigits(string digits)
    {
        var remainder = 0;
        foreach (var digit in digits)
        {
            remainder = ((remainder * 10) + (digit - '0')) % Modulus;
        }

        return remainder.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0');
    }
}
