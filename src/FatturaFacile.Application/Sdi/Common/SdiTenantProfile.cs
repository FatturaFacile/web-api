// <copyright file="SdiTenantProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Sales.Tax;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Sdi.Common;

/// <summary>
/// What the settings of a tenant say about its FatturaPA files.
/// </summary>
/// <param name="Street">The street of the registered office, with the house number.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="City">The city.</param>
/// <param name="Province">The province.</param>
/// <param name="Regime">The RegimeFiscale, RF01 when none is stated.</param>
/// <param name="ZeroRateNature">The nature of zero rated lines that state none.</param>
/// <param name="SendingEnabled">Whether the tenant allows the transmission to SDI.</param>
public sealed record SdiTenantProfile(
    string? Street,
    string? PostalCode,
    string? City,
    string? Province,
    string Regime,
    string? ZeroRateNature,
    bool SendingEnabled)
{
    private const string FlatRateRegime = "RF19";

    private static readonly string[] OffValues = [string.Empty, "0", "false"];

    /// <summary>
    /// Gets a value indicating whether the tenant is in the flat-rate regime.
    /// </summary>
    public bool IsFlatRate => string.Equals(Regime, FlatRateRegime, StringComparison.Ordinal);

    /// <summary>
    /// Reads the profile from the settings, then from the "company" preferences the documents print.
    /// </summary>
    /// <param name="tenant">The tenant.</param>
    /// <returns>The profile.</returns>
    public static SdiTenantProfile From(Tenant tenant)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        var settings = tenant.Settings ?? new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        var preferences = settings.TryGetValue("preferences", out var stored) ? stored : default;
        var company = Member(preferences, "company");

        var street = Text(Member(company, "street"));
        var houseNumber = Text(Member(company, "house_number"));
        if (street is not null && houseNumber is not null)
        {
            street += " " + houseNumber;
        }

        return new SdiTenantProfile(
            Setting(settings, "street") ?? street,
            Setting(settings, "postal_code") ?? Text(Member(company, "postal_code")),
            Setting(settings, "city") ?? Text(Member(company, "city")),
            Setting(settings, "province") ?? Text(Member(company, "province")),
            TenantFiscalPreferences.From(tenant).Regime,
            Setting(settings, "sdi_zero_rate_nature"),
            !IsOff(Member(Member(preferences, "sdi"), "send_enabled")));
    }

    private static string? Setting(IReadOnlyDictionary<string, JsonElement> settings, string key) =>
        settings.TryGetValue(key, out var value) ? Text(value) : null;

    private static JsonElement Member(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) ? value : default;

    private static string? Text(JsonElement element)
    {
        if (element.ValueKind is not (JsonValueKind.String or JsonValueKind.Number))
        {
            return null;
        }

        var text = element.ToString();
        return string.IsNullOrWhiteSpace(text) ? null : text;
    }

    private static bool IsOff(JsonElement element) =>
        element.ValueKind == JsonValueKind.False
        || (element.ValueKind is JsonValueKind.Number or JsonValueKind.String && OffValues.Contains(element.ToString(), StringComparer.Ordinal));
}
