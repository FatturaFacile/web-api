// <copyright file="TenantFiscalPreferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales.Fiscal;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// The fiscal preferences of a tenant (settings "preferences.fiscal", with "regime_fiscale" as a fallback).
/// </summary>
/// <param name="Regime">The fiscal regime.</param>
/// <param name="DefaultFund">The default fund.</param>
/// <param name="DefaultWithholding">The default withholding.</param>
/// <param name="EnasarcoEnabled">Whether ENASARCO applies by default.</param>
/// <param name="StampDutyChargedToCustomer">Whether the stamp duty is charged to the customer by default.</param>
public sealed record TenantFiscalPreferences(
    string Regime,
    ItalianFiscalFund? DefaultFund,
    ItalianFiscalWithholding? DefaultWithholding,
    bool EnasarcoEnabled,
    bool StampDutyChargedToCustomer)
{
    /// <summary>Reads the preferences.</summary>
    /// <param name="tenant">The tenant.</param>
    /// <returns>The preferences.</returns>
    public static TenantFiscalPreferences From(Tenant? tenant)
    {
        JsonElement settings = default;
        JsonElement fiscal = default;
        if (tenant?.Settings is { } stored)
        {
            if (stored.TryGetValue("regime_fiscale", out var legacy))
            {
                settings = legacy;
            }

            if (stored.TryGetValue("preferences", out var preferences))
            {
                fiscal = Member(preferences, "fiscal");
            }
        }

        var regime = Text(Member(fiscal, "regime_fiscale")) ?? Text(settings);
        return new TenantFiscalPreferences(
            string.IsNullOrEmpty(regime) ? ItalianFiscalCatalog.DefaultRegime : regime.ToUpperInvariant(),
            Fund(Member(fiscal, "default_fund")),
            Withholding(Member(fiscal, "default_withholding")),
            Flag(Member(fiscal, "enasarco_enabled")),
            !string.Equals(Text(Member(fiscal, "stamp_duty_charge_mode")), "issuer", StringComparison.Ordinal));
    }

    private static ItalianFiscalFund? Fund(JsonElement option) => !IsEnabled(option)
        ? null
        : new ItalianFiscalFund(
            (Text(Member(option, "type")) ?? ItalianFiscalCatalog.DefaultFundType).ToUpperInvariant(),
            Number(Member(option, "percent")) ?? 0m,
            Number(Member(option, "vat_rate")),
            Text(Member(option, "natura"))?.ToUpperInvariant(),
            Flag(Member(option, "withholding_applies")));

    private static ItalianFiscalWithholding? Withholding(JsonElement option) => !IsEnabled(option)
        ? null
        : new ItalianFiscalWithholding(
            (Text(Member(option, "type")) ?? ItalianFiscalCatalog.DefaultWithholdingType).ToUpperInvariant(),
            (Text(Member(option, "reason")) ?? ItalianFiscalCatalog.DefaultWithholdingReason).ToUpperInvariant(),
            Number(Member(option, "rate")) ?? 0m,
            Number(Member(option, "taxable_percent")) ?? 100m,
            Flag(Member(option, "includes_fund")));

    private static bool IsEnabled(JsonElement option) =>
        option.ValueKind == JsonValueKind.Object
        && option.GetPropertyCount() > 0
        && Member(option, "enabled").ValueKind != JsonValueKind.False;

    private static JsonElement Member(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) ? value : default;

    private static string? Text(JsonElement element) =>
        element.ValueKind == JsonValueKind.String && element.GetString() is { Length: > 0 } text ? text : null;

    private static decimal? Number(JsonElement element) =>
        element.ValueKind is JsonValueKind.Number or JsonValueKind.String
        && decimal.TryParse(element.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var number)
            ? number
            : null;

    private static bool Flag(JsonElement element) =>
        element.ValueKind == JsonValueKind.True || (element.ValueKind is JsonValueKind.Number or JsonValueKind.String && element.ToString() is not ("" or "0"));
}
