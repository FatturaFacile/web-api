// <copyright file="PaymentReminderSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Sales.Reminders;

/// <summary>
/// The dunning settings of a company, from the "invoice" preferences with the Laravel defaults.
/// </summary>
public sealed class PaymentReminderSettings
{
    private const int DefaultMaxLevel = 3;
    private const decimal DefaultInterestRate = 5m;
    private const decimal SecondLevelFee = 20m;
    private const decimal LaterLevelFee = 50m;

    private readonly JsonElement _preferences;

    private PaymentReminderSettings(JsonElement preferences)
    {
        _preferences = preferences;
    }

    /// <summary>
    /// Gets the highest escalation level.
    /// </summary>
    public int MaxLevel => Math.Max(1, (int)(Number("reminder_max_level") ?? DefaultMaxLevel));

    /// <summary>
    /// Gets the yearly default interest rate (Swiss CO art. 104).
    /// </summary>
    public decimal InterestRatePercent => Math.Round(Number("reminder_interest_rate_percent") ?? DefaultInterestRate, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Reads the settings of a company.
    /// </summary>
    /// <param name="tenant">The company.</param>
    /// <returns>The settings.</returns>
    public static PaymentReminderSettings From(Tenant tenant)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        return new PaymentReminderSettings(tenant.Preferences().TryGetValue("invoice", out var stored) ? stored : default);
    }

    /// <summary>
    /// The dunning fee of a level: nothing for the first reminder, then 20 and 50.
    /// </summary>
    /// <param name="level">The level.</param>
    /// <returns>The fee.</returns>
    public decimal Fee(int level)
    {
        var fallback = level switch
        {
            1 => 0m,
            2 => SecondLevelFee,
            _ => LaterLevelFee,
        };
        var key = string.Create(CultureInfo.InvariantCulture, $"reminder_level_{level}_fee");
        return Math.Round(Number(key) ?? fallback, 2, MidpointRounding.AwayFromZero);
    }

    private decimal? Number(string name)
    {
        var text = _preferences.ValueKind == JsonValueKind.Object && _preferences.TryGetProperty(name, out var value)
            ? value.ToString()
            : null;
        return decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var number) ? number : null;
    }
}
