// <copyright file="Tenant.Privacy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.Domain.Platform;

/// <content>
/// The privacy settings of the tenant: the "privacy" subtree of the settings.
/// </content>
public sealed partial class Tenant
{
    private const string PrivacyKey = "privacy";
    private const string DsrDeadlineKey = "dsr_deadline_days";

    /// <summary>
    /// Gets the number of days in which a data subject request must be answered: the stored value when it is valid, else
    /// <see cref="PrivacyDeadlines.DefaultDeadlineDays"/>.
    /// </summary>
    /// <returns>The days.</returns>
    public int PrivacyDeadlineDays() =>
        Settings is not null && Settings.TryGetValue(PrivacyKey, out var privacy) && ReadDeadline(privacy) is { } days
            ? days
            : PrivacyDeadlines.DefaultDeadlineDays;

    /// <summary>
    /// Stores the number of days in which a data subject request must be answered.
    /// </summary>
    /// <param name="days">The days, within <see cref="PrivacyDeadlines.MinDeadlineDays"/> and <see cref="PrivacyDeadlines.MaxDeadlineDays"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The days are out of range.</exception>
    public void SetPrivacyDeadlineDays(int days)
    {
        if (!PrivacyDeadlines.IsValidDeadline(days))
        {
            throw new ArgumentOutOfRangeException(nameof(days), days, "The deadline is out of range.");
        }

        var settings = ToObject(Settings);
        var privacy = settings[PrivacyKey] as JsonObject ?? [];
        privacy[DsrDeadlineKey] = days;
        settings[PrivacyKey] = privacy;
        Settings = ToDictionary(settings);
    }

    private static int? ReadDeadline(JsonElement privacy) =>
        privacy.ValueKind == JsonValueKind.Object && privacy.TryGetProperty(DsrDeadlineKey, out var days) ? ValidDays(days) : null;

    private static int? ValidDays(JsonElement days) =>
        days.ValueKind == JsonValueKind.Number && days.TryGetInt32(out var value) && PrivacyDeadlines.IsValidDeadline(value) ? value : null;
}
