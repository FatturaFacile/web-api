// <copyright file="Tenant.Localization.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Domain.Platform;

/// <content>The localization settings kept in the company settings.</content>
public sealed partial class Tenant
{
    private const string LocalizationKey = "localization";

    /// <summary>Reads the localization settings, or the defaults of the country.</summary>
    /// <returns>The settings.</returns>
    public LocaleSettings ReadLocaleSettings()
    {
        var fallback = LocaleSettings.DefaultFor(Country);
        if (ToObject(Settings)[LocalizationKey] is not JsonObject stored || stored["active_locales"] is not JsonArray { Count: > 0 } active)
        {
            return fallback;
        }

        List<string> locales = [.. active.Select(node => node!.GetValue<string>())];
        var preferred = stored["default_locale"]?.GetValue<string>();
        var number = stored["number_format"] is JsonObject format
            ? new NumberFormatSettings(format["decimal_separator"]!.GetValue<string>(), format["thousands_separator"]!.GetValue<string>())
            : null;
        return new LocaleSettings(locales, preferred is not null && locales.Contains(preferred) ? preferred : locales[0], number, stored["date_format"]?.GetValue<string>());
    }

    /// <summary>Stores the localization settings.</summary>
    /// <param name="settings">The settings.</param>
    public void ChangeLocaleSettings(LocaleSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        var stored = new JsonObject
        {
            ["active_locales"] = new JsonArray([.. settings.ActiveLocales.Select(code => (JsonNode?)JsonValue.Create(code))]),
            ["default_locale"] = settings.DefaultLocale,
            ["date_format"] = settings.DateFormat,
        };
        if (settings.NumberFormat is { } number)
        {
            stored["number_format"] = new JsonObject { ["decimal_separator"] = number.DecimalSeparator, ["thousands_separator"] = number.ThousandsSeparator };
        }

        var all = ToObject(Settings);
        all[LocalizationKey] = stored;
        Settings = ToDictionary(all);
    }
}
