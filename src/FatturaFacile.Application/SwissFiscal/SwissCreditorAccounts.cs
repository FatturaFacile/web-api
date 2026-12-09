// <copyright file="SwissCreditorAccounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Application.Common.Validation;
using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// Chooses the account and the reference of the payment slip of an invoice (SIX rules): a QR-IBAN takes a QR reference,
/// a regular IBAN takes a creditor reference or none.
/// </summary>
public static class SwissCreditorAccounts
{
    private const int QrPrefixLength = 6;
    private const int QrPayloadLength = 26;
    private const int CreditorSeedLength = 21;

    /// <summary>
    /// The accounts of the company, the QR-IBAN first.
    /// </summary>
    /// <param name="tenant">The company.</param>
    /// <returns>The configured accounts without spaces.</returns>
    public static IReadOnlyList<string> Candidates(Tenant tenant)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        return [.. new[] { tenant.QrIban, tenant.Iban }.Select(IbanValidator.Normalize).Where(iban => iban.Length > 0).Distinct(StringComparer.Ordinal)];
    }

    /// <summary>
    /// The first QR-IBAN of the company.
    /// </summary>
    /// <param name="tenant">The company.</param>
    /// <returns>The account, or <see langword="null"/>.</returns>
    public static string? QrAccount(Tenant tenant) => Candidates(tenant).FirstOrDefault(IbanValidator.IsSwissQrIban);

    /// <summary>
    /// The first regular Swiss or Liechtenstein IBAN of the company.
    /// </summary>
    /// <param name="tenant">The company.</param>
    /// <returns>The account, or <see langword="null"/>.</returns>
    public static string? StandardAccount(Tenant tenant) =>
        Candidates(tenant).FirstOrDefault(iban => IbanValidator.IsSwissOrLiechtensteinIban(iban) && !IbanValidator.IsSwissQrIban(iban));

    /// <summary>
    /// Derives the account and the reference from the preferences of the company and the number of the invoice.
    /// </summary>
    /// <param name="tenant">The company.</param>
    /// <param name="invoiceNumber">The invoice number.</param>
    /// <param name="invoiceId">The invoice, used when the number has no digit.</param>
    /// <returns>The account, or <see langword="null"/> when no account can be used.</returns>
    public static SwissCreditorAccount? Derive(Tenant tenant, string invoiceNumber, Guid invoiceId)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        ArgumentNullException.ThrowIfNull(invoiceNumber);
        var qrIban = QrAccount(tenant);
        var standard = StandardAccount(tenant);
        var seed = new string([.. invoiceNumber.Where(char.IsAsciiDigit)]);
        if (seed.Length == 0)
        {
            var hash = SHA256.HashData(invoiceId.ToByteArray());
            seed = BinaryPrimitives.ReadUInt32BigEndian(hash).ToString(CultureInfo.InvariantCulture);
        }

        var preferred = tenant.DefaultReferenceType.ToUpperInvariant();
        var creditorReference = string.Equals(preferred, QrBillReferenceTypes.CreditorReference, StringComparison.Ordinal);
        var preferStandard = standard is not null && (creditorReference || string.Equals(preferred, QrBillReferenceTypes.None, StringComparison.Ordinal));
        return (qrIban is not null && !preferStandard, standard) switch
        {
            (true, _) => new SwissCreditorAccount(qrIban!, QrBillReferenceTypes.QrReference, QrReference(tenant.QrrPrefix, seed)),
            (false, null) => null,
            (false, { } iban) => Standard(iban, creditorReference, seed),
        };
    }

    private static SwissCreditorAccount Standard(string iban, bool creditorReference, string seed)
    {
        var tail = seed.Length > CreditorSeedLength ? seed[^CreditorSeedLength..] : seed;
        return creditorReference
            ? new SwissCreditorAccount(iban, QrBillReferenceTypes.CreditorReference, SwissPaymentReference.CreateCreditorReference(tail))
            : new SwissCreditorAccount(iban, QrBillReferenceTypes.None, string.Empty);
    }

    private static string QrReference(string? tenantPrefix, string seed)
    {
        var prefix = new string([.. (tenantPrefix ?? string.Empty).Where(char.IsAsciiDigit).Take(QrPrefixLength)]);
        if (prefix.Length > 0)
        {
            prefix = prefix.PadLeft(QrPrefixLength, '0');
        }

        var room = QrPayloadLength - prefix.Length;
        return SwissPaymentReference.CreateQrReference(prefix + (seed.Length > room ? seed[^room..] : seed.PadLeft(room, '0')));
    }
}
