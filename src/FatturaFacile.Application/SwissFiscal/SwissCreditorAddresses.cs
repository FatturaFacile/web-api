// <copyright file="SwissCreditorAddresses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// Reads the creditor of a payment slip from the "company" preferences: structured fields, or two combined lines.
/// </summary>
public static partial class SwissCreditorAddresses
{
    private const int CountryLength = 2;

    [GeneratedRegex(@"^(?<code>[A-Za-z0-9-]{3,16})\s+(?<city>.+)$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Locality { get; }

    [GeneratedRegex(@"^(?<street>.+?)\s+(?<number>\d+[A-Za-z]?([-/]\d+[A-Za-z]?)?)$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex StreetNumber { get; }

    /// <summary>
    /// The creditor of the company.
    /// </summary>
    /// <param name="tenant">The company.</param>
    /// <returns>The untruncated address, or <see langword="null"/> when it is incomplete.</returns>
    public static SwissQrBillAddress? From(Tenant tenant)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        var company = tenant.Preferences().TryGetValue("company", out var stored) ? stored : default;
        var name = (string.IsNullOrWhiteSpace(tenant.LegalName) ? tenant.Name : tenant.LegalName).Trim();
        var street = Text(company, "street");
        var number = Text(company, "house_number");
        var postalCode = Text(company, "postal_code");
        var city = Text(company, "city");
        if (street.Length == 0 || postalCode.Length == 0 || city.Length == 0)
        {
            var place = Locality.Match(Text(company, "address_line_2"));
            var line = StreetNumber.Match(Text(company, "address_line_1"));
            street = line.Success ? line.Groups["street"].Value : Text(company, "address_line_1");
            number = line.Groups["number"].Value;
            postalCode = place.Groups["code"].Value;
            city = place.Groups["city"].Value.Trim();
        }

        var country = Text(company, "country");
        country = (country.Length > 0 ? country : tenant.Country).ToUpperInvariant();
        var houseNumber = number.Length > 0 ? number : null;
        string[] required = [name, street, postalCode, city];
        return Array.Exists(required, value => value.Length == 0) || country.Length != CountryLength
            ? null
            : new SwissQrBillAddress(name, street, houseNumber, postalCode, city, country);
    }

    private static string Text(JsonElement company, string name) =>
        company.ValueKind == JsonValueKind.Object && company.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()!.Trim()
            : string.Empty;
}
