// <copyright file="Tenant.Profile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.RegularExpressions;
using FatturaFacile.Domain.Banking;

namespace FatturaFacile.Domain.Platform;

/// <content>
/// The billing profile of the tenant: bank details, Swiss QR-bill options, e-invoice (SDI) and customs identifiers and the
/// free-form settings (columns of the Laravel "tenants" table).
/// </content>
public sealed partial class Tenant
{
    /// <summary>
    /// The maximum length of an IBAN.
    /// </summary>
    public const int IbanMaxLength = 34;

    /// <summary>
    /// The length of an SDI recipient code.
    /// </summary>
    public const int SdiCodeLength = 7;

    /// <summary>
    /// The maximum length of a customs exporter number.
    /// </summary>
    public const int ExporterNumberMaxLength = 50;

    /// <summary>
    /// The maximum length of an EORI number.
    /// </summary>
    public const int EoriMaxLength = 17;

    /// <summary>
    /// The length of an ISO 4217 currency code.
    /// </summary>
    public const int CurrencyLength = 3;

    /// <summary>
    /// The highest document quota that can be set, in points.
    /// </summary>
    public const decimal MaxDocumentQuotaPoints = 99_999_999m;

    private static readonly string[] ReservedSettingsKeyList = ["preferences", "security", "privacy"];

    /// <summary>
    /// Gets the subtrees of <see cref="Settings"/> that only their own endpoints write (preferences, two-factor policy).
    /// </summary>
    public static IReadOnlyList<string> ReservedSettingsKeys => ReservedSettingsKeyList;

    /// <summary>
    /// Gets the IBAN of the tenant account, when known.
    /// </summary>
    public string? Iban { get; private set; }

    /// <summary>
    /// Gets the QR-IBAN used on the Swiss QR-bill, when known.
    /// </summary>
    public string? QrIban { get; private set; }

    /// <summary>
    /// Gets the prefix (up to six digits) of the QR reference numbers.
    /// </summary>
    public string? QrrPrefix { get; private set; }

    /// <summary>
    /// Gets the payment reference type of the QR-bill, one of <see cref="QrReferenceTypes.All"/>.
    /// </summary>
    public string DefaultReferenceType { get; private set; } = QrReferenceTypes.Qrr;

    /// <summary>
    /// Gets the perforation line of the QR-bill, one of <see cref="QrBillPerforations.All"/>.
    /// </summary>
    public string QrBillPerforation { get; private set; } = QrBillPerforations.DashedLineWithScissors;

    /// <summary>
    /// Gets the SDI recipient code of the tenant, when known.
    /// </summary>
    public string? SdiCode { get; private set; }

    /// <summary>
    /// Gets the certified e-mail (PEC) address of the tenant, when known.
    /// </summary>
    public string? PecEmail { get; private set; }

    /// <summary>
    /// Gets the customs approved exporter number, when known.
    /// </summary>
    public string? CustomsApprovedExporterNumber { get; private set; }

    /// <summary>
    /// Gets the REX exporter number, when known.
    /// </summary>
    public string? RexExporterNumber { get; private set; }

    /// <summary>
    /// Gets the EORI number, when known.
    /// </summary>
    public string? EoriNumber { get; private set; }

    /// <summary>
    /// Gets the free-form settings (for example "regime_fiscale"), or <see langword="null"/> when none were saved.
    /// </summary>
    public IReadOnlyDictionary<string, JsonElement>? Settings { get; private set; }

    /// <summary>
    /// Gets the yearly document quota in points (an invoice costs one point, a commercial document a tenth), or
    /// <see langword="null"/> when the quota is not enforced.
    /// </summary>
    public decimal? DocumentQuotaPoints { get; private set; }

    /// <summary>
    /// Gets the maximum number of users, or <see langword="null"/> for the plan default.
    /// </summary>
    public int? MaxUsers { get; private set; }

    /// <summary>
    /// Gets the maximum number of custom roles, or <see langword="null"/> for the plan default.
    /// </summary>
    public int? MaxCustomRoles { get; private set; }

    [GeneratedRegex(@"^\d{1,6}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex DigitsPattern { get; }

    /// <summary>
    /// Moves the tenant to another country.
    /// </summary>
    /// <param name="country">One of <see cref="SupportedCountries.Codes"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="country"/> is not supported.</exception>
    public void ChangeCountry(string country) =>
        Country = SupportedCountries.IsSupported(country)
            ? country
            : throw new ArgumentOutOfRangeException(nameof(country), country, "The country is not supported.");

    /// <summary>
    /// Changes the default currency.
    /// </summary>
    /// <param name="currency">A three-letter ISO 4217 code.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="currency"/> is not three characters long.</exception>
    public void ChangeDefaultCurrency(string currency)
    {
        var trimmed = currency?.Trim();
        DefaultCurrency = trimmed is { Length: CurrencyLength }
            ? trimmed
            : throw new ArgumentOutOfRangeException(nameof(currency), currency, "The currency must have three characters.");
    }

    /// <summary>
    /// Sets the IBAN of the tenant account.
    /// </summary>
    /// <param name="iban">The IBAN, or <see langword="null"/> to clear it.</param>
    /// <exception cref="ArgumentOutOfRangeException">The IBAN is longer than <see cref="IbanMaxLength"/>.</exception>
    public void ChangeIban(string? iban) => Iban = Limit(iban, IbanMaxLength, nameof(iban));

    /// <summary>
    /// Sets the QR-IBAN of the Swiss QR-bill.
    /// </summary>
    /// <param name="qrIban">A valid QR-IBAN, or <see langword="null"/> to clear it.</param>
    /// <exception cref="ArgumentException"><paramref name="qrIban"/> is not a valid QR-IBAN.</exception>
    public void ChangeQrIban(string? qrIban)
    {
        var value = Limit(qrIban, IbanMaxLength, nameof(qrIban));
        QrIban = value is null || IbanChecks.IsValidQrIban(value)
            ? value
            : throw new ArgumentException("The QR-IBAN must be a Swiss or Liechtenstein IBAN with an institution identifier between 30000 and 31999.", nameof(qrIban));
    }

    /// <summary>
    /// Sets the prefix of the QR reference numbers.
    /// </summary>
    /// <param name="prefix">One to six digits, or <see langword="null"/> to clear it.</param>
    /// <exception cref="ArgumentException"><paramref name="prefix"/> is not made of one to six digits.</exception>
    public void ChangeQrrPrefix(string? prefix)
    {
        var value = Limit(prefix, int.MaxValue, nameof(prefix));
        QrrPrefix = value is null || DigitsPattern.IsMatch(value)
            ? value
            : throw new ArgumentException("The prefix must be made of one to six digits.", nameof(prefix));
    }

    /// <summary>
    /// Sets the payment reference type of the QR-bill.
    /// </summary>
    /// <param name="referenceType">One of <see cref="QrReferenceTypes.All"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="referenceType"/> is not supported.</exception>
    public void ChangeDefaultReferenceType(string referenceType) =>
        DefaultReferenceType = QrReferenceTypes.IsValid(referenceType)
            ? referenceType
            : throw new ArgumentOutOfRangeException(nameof(referenceType), referenceType, "The reference type is not supported.");

    /// <summary>
    /// Sets the perforation line of the QR-bill.
    /// </summary>
    /// <param name="perforation">One of <see cref="QrBillPerforations.All"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="perforation"/> is not supported.</exception>
    public void ChangeQrBillPerforation(string perforation) =>
        QrBillPerforation = QrBillPerforations.IsValid(perforation)
            ? perforation
            : throw new ArgumentOutOfRangeException(nameof(perforation), perforation, "The perforation is not supported.");

    /// <summary>
    /// Sets the SDI recipient code.
    /// </summary>
    /// <param name="code">Seven characters, or <see langword="null"/> to clear it.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="code"/> is not seven characters long.</exception>
    public void ChangeSdiCode(string? code)
    {
        var value = Limit(code, int.MaxValue, nameof(code));
        SdiCode = value is null || value.Length == SdiCodeLength
            ? value
            : throw new ArgumentOutOfRangeException(nameof(code), code, "The SDI code must have seven characters.");
    }

    /// <summary>
    /// Sets the certified e-mail (PEC) address.
    /// </summary>
    /// <param name="email">An e-mail address, or <see langword="null"/> to clear it.</param>
    /// <exception cref="ArgumentException"><paramref name="email"/> is not an e-mail address.</exception>
    public void ChangePecEmail(string? email)
    {
        var value = Limit(email, int.MaxValue, nameof(email));
        PecEmail = value?.Contains('@', StringComparison.Ordinal) != false
            ? value
            : throw new ArgumentException("The PEC address must be an e-mail address.", nameof(email));
    }

    /// <summary>
    /// Sets the customs approved exporter number.
    /// </summary>
    /// <param name="number">The number, or <see langword="null"/> to clear it.</param>
    /// <exception cref="ArgumentOutOfRangeException">The number is longer than <see cref="ExporterNumberMaxLength"/>.</exception>
    public void ChangeCustomsApprovedExporterNumber(string? number) =>
        CustomsApprovedExporterNumber = Limit(number, ExporterNumberMaxLength, nameof(number));

    /// <summary>
    /// Sets the REX exporter number.
    /// </summary>
    /// <param name="number">The number, or <see langword="null"/> to clear it.</param>
    /// <exception cref="ArgumentOutOfRangeException">The number is longer than <see cref="ExporterNumberMaxLength"/>.</exception>
    public void ChangeRexExporterNumber(string? number) =>
        RexExporterNumber = Limit(number, ExporterNumberMaxLength, nameof(number));

    /// <summary>
    /// Sets the EORI number.
    /// </summary>
    /// <param name="eori">A formally valid EORI number, or <see langword="null"/> to clear it.</param>
    /// <exception cref="ArgumentException"><paramref name="eori"/> is not a valid EORI number.</exception>
    public void ChangeEoriNumber(string? eori)
    {
        var value = Limit(eori, EoriMaxLength, nameof(eori));
        EoriNumber = value is null || FiscalIdentifiers.IsValidEori(value)
            ? value
            : throw new ArgumentException("The EORI number is not formally valid.", nameof(eori));
    }

    /// <summary>
    /// Sets the yearly document quota.
    /// </summary>
    /// <param name="points">The quota in points (0 to 99,999,999), or <see langword="null"/> to stop enforcing it.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="points"/> is out of range.</exception>
    public void ChangeDocumentQuotaPoints(decimal? points)
    {
        if (points is < 0 or > MaxDocumentQuotaPoints)
        {
            throw new ArgumentOutOfRangeException(nameof(points), points, "The quota must be between 0 and 99999999 points.");
        }

        DocumentQuotaPoints = points;
    }

    /// <summary>
    /// Sets the user and custom role limits.
    /// </summary>
    /// <param name="maxUsers">The maximum number of users, or <see langword="null"/> for the plan default.</param>
    /// <param name="maxCustomRoles">The maximum number of custom roles, or <see langword="null"/> for the plan default.</param>
    /// <exception cref="ArgumentOutOfRangeException">A limit is negative.</exception>
    public void ChangeLimits(int? maxUsers, int? maxCustomRoles)
    {
        if (maxUsers is < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxUsers), maxUsers, "The limit cannot be negative.");
        }

        if (maxCustomRoles is < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxCustomRoles), maxCustomRoles, "The limit cannot be negative.");
        }

        MaxUsers = maxUsers;
        MaxCustomRoles = maxCustomRoles;
    }

    /// <summary>
    /// Merges the incoming settings into the stored ones, key by key. The reserved subtrees
    /// (<see cref="ReservedSettingsKeys"/>) are never replaced: they have their own endpoints, and a body that sent them
    /// here would wipe them (the two-factor requirement included).
    /// </summary>
    /// <param name="incoming">The settings to merge.</param>
    public void MergeSettings(IReadOnlyDictionary<string, JsonElement> incoming)
    {
        ArgumentNullException.ThrowIfNull(incoming);
        Dictionary<string, JsonElement> merged = Settings is null ? [with(StringComparer.Ordinal)] : new(Settings, StringComparer.Ordinal);
        foreach (var (key, value) in incoming)
        {
            if (!ReservedSettingsKeyList.Contains(key, StringComparer.Ordinal))
            {
                merged[key] = value.Clone();
            }
        }

        Settings = merged;
    }

    private static string? Limit(string? value, int maxLength, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
        return trimmed.Length <= maxLength
            ? trimmed
            : throw new ArgumentOutOfRangeException(parameterName, trimmed.Length, "The value is too long.");
    }
}
