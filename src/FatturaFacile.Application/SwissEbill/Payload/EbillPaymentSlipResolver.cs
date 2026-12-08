// <copyright file="EbillPaymentSlipResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Common.Validation;
using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.SwissEbill.Payload;

/// <summary>
/// Chooses the account and reference of an invoice and reads the creditor address (Laravel "SwissQrBillService").
/// </summary>
public static partial class EbillPaymentSlipResolver
{
    private const int QrPrefixLength = 6;
    private const int QrPayloadLength = 26;
    private const int CreditorSeedLength = 21;
    private const int NameMaxLength = 70;
    private const int PostalCodeMaxLength = 16;
    private const int CityMaxLength = 35;
    private const int CountryLength = 2;

    [GeneratedRegex(@"^(?<code>[A-Za-z0-9-]{3,16})\s+(?<city>.+)$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Locality { get; }

    /// <summary>
    /// Resolves the payment data.
    /// </summary>
    /// <param name="tenant">The biller.</param>
    /// <param name="invoice">The invoice.</param>
    /// <returns>The data, or <see langword="null"/> when no valid QR-bill can be issued for the invoice.</returns>
    public static EbillPaymentSlip? Resolve(Tenant tenant, Invoice invoice)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        ArgumentNullException.ThrowIfNull(invoice);
        if (invoice.Currency is not ("CHF" or "EUR") || invoice.TotalGross <= invoice.TotalPaid
            || Account(tenant, invoice) is not { } account)
        {
            return null;
        }

        var company = Company(tenant);
        var name = Cut(string.IsNullOrWhiteSpace(tenant.LegalName) ? tenant.Name : tenant.LegalName, NameMaxLength);
        var street = Text(company, "street");
        var number = Text(company, "house_number");
        var postalCode = Text(company, "postal_code");
        var city = Text(company, "city");
        if (street.Length == 0 || postalCode.Length == 0 || city.Length == 0)
        {
            var place = Locality.Match(Text(company, "address_line_2"));
            street = Text(company, "address_line_1");
            number = string.Empty;
            postalCode = place.Groups["code"].Value;
            city = place.Groups["city"].Value.Trim();
        }

        var country = Text(company, "country");
        country = (country.Length > 0 ? country : tenant.Country).ToUpperInvariant();
        string[] required = [name, street, postalCode, city];
        return Array.Exists(required, value => value.Length == 0) || country.Length != CountryLength
            ? null
            : new EbillPaymentSlip(
                account.Iban,
                account.ReferenceType,
                account.Reference,
                name,
                Cut($"{street} {number}", NameMaxLength),
                Cut(postalCode, PostalCodeMaxLength),
                Cut(city, CityMaxLength),
                country);
    }

    private static (string Iban, string ReferenceType, string Reference)? Account(Tenant tenant, Invoice invoice)
    {
        var candidates = new[] { tenant.QrIban, tenant.Iban }.Select(IbanValidator.Normalize).Where(iban => iban.Length > 0).ToList();
        var qrIban = candidates.FirstOrDefault(IbanValidator.IsSwissQrIban);
        var standard = candidates.FirstOrDefault(iban => IbanValidator.IsSwissOrLiechtensteinIban(iban) && !IbanValidator.IsSwissQrIban(iban));
        var seed = new string([.. invoice.InvoiceNumber.Where(char.IsAsciiDigit)]);
        if (seed.Length == 0)
        {
            var hash = SHA256.HashData(invoice.Id.ToByteArray());
            seed = BinaryPrimitives.ReadUInt32BigEndian(hash).ToString(CultureInfo.InvariantCulture);
        }

        var preferred = tenant.DefaultReferenceType.ToUpperInvariant();
        var creditorReference = string.Equals(preferred, QrBillReferenceTypes.CreditorReference, StringComparison.Ordinal);
        var preferStandard = standard is not null && (creditorReference || string.Equals(preferred, QrBillReferenceTypes.None, StringComparison.Ordinal));
        return (qrIban is not null && !preferStandard, standard) switch
        {
            (true, _) => (qrIban!, QrBillReferenceTypes.QrReference, QrReference(tenant.QrrPrefix, seed)),
            (false, null) => null,
            (false, { } iban) => Standard(iban, creditorReference, seed),
        };
    }

    private static (string Iban, string ReferenceType, string Reference) Standard(string iban, bool creditorReference, string seed)
    {
        var tail = seed.Length > CreditorSeedLength ? seed[^CreditorSeedLength..] : seed;
        return creditorReference
            ? (iban, QrBillReferenceTypes.CreditorReference, SwissPaymentReference.CreateCreditorReference(tail))
            : (iban, QrBillReferenceTypes.None, string.Empty);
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

    private static JsonElement Company(Tenant tenant) =>
        tenant.Preferences().TryGetValue("company", out var company) ? company : default;

    private static string Text(JsonElement company, string name) =>
        company.ValueKind == JsonValueKind.Object && company.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()!.Trim()
            : string.Empty;

    private static string Cut(string value, int length)
    {
        var trimmed = value.Trim();
        return trimmed.Length > length ? trimmed[..length] : trimmed;
    }
}
