// <copyright file="PagoPaNotices.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>Builds the payment identifier (IUV) and the number of a PagoPA payment notice, and the content of its QR code.</summary>
public static class PagoPaNotices
{
    /// <summary>The code of a configuration that has run out of numbers.</summary>
    public const string SequenceExhausted = "pagopa_iuv_exhausted";

    private const long ProgressiveLimit13 = 10_000_000_000_000;
    private const long ProgressiveLimit17 = 100_000_000_000_000_000;
    private const long CheckModulus = 93;

    /// <summary>Builds the IUV and the notice number of the next payment.</summary>
    /// <param name="auxDigit">The aux digit, see <see cref="PagoPaAuxDigits"/>.</param>
    /// <param name="applicationCode">The application code, two digits (aux digit 0).</param>
    /// <param name="segregationCode">The segregation code, two digits (aux digit 3).</param>
    /// <param name="sequence">The progressive number, from 1.</param>
    /// <returns>The IUV and the notice number.</returns>
    /// <exception cref="BusinessRuleViolationException">The progressive number does not fit the notice number.</exception>
    public static (string Iuv, string NoticeNumber) Build(string auxDigit, string applicationCode, string? segregationCode, long sequence)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(auxDigit);
        ArgumentNullException.ThrowIfNull(applicationCode);
        ArgumentOutOfRangeException.ThrowIfLessThan(sequence, 1);
        var coded = string.Equals(auxDigit, PagoPaAuxDigits.Aux0, StringComparison.Ordinal) || string.Equals(auxDigit, PagoPaAuxDigits.Aux3, StringComparison.Ordinal);
        if (sequence >= (coded ? ProgressiveLimit13 : ProgressiveLimit17))
        {
            throw new BusinessRuleViolationException(SequenceExhausted, "The configuration has run out of payment identifiers.");
        }

        if (!coded)
        {
            var plain = sequence.ToString("D17", CultureInfo.InvariantCulture);
            return (plain, auxDigit + plain);
        }

        var code = string.Equals(auxDigit, PagoPaAuxDigits.Aux0, StringComparison.Ordinal) ? applicationCode : segregationCode ?? string.Empty;
        var progressive = sequence.ToString("D13", CultureInfo.InvariantCulture);
        var check = (long.Parse(code + progressive, CultureInfo.InvariantCulture) % CheckModulus).ToString("D2", CultureInfo.InvariantCulture);
        var iuv = progressive + check;
        return (iuv, auxDigit + code + iuv);
    }

    /// <summary>Builds the content of the QR code of a payment notice.</summary>
    /// <param name="noticeNumber">The notice number.</param>
    /// <param name="creditorFiscalCode">The fiscal code of the creditor.</param>
    /// <param name="amountCents">The amount, in cents.</param>
    /// <returns>The content.</returns>
    public static string QrPayload(string noticeNumber, string creditorFiscalCode, long amountCents) =>
        string.Create(CultureInfo.InvariantCulture, $"PAGOPA|002|{noticeNumber}|{creditorFiscalCode}|{amountCents}");
}
