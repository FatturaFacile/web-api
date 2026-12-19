// <copyright file="RosterSurcharges.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>The minutes of a shift that attract a supplement, and the supplements of the jurisdiction.</summary>
public sealed record RosterSurcharges
{
    /// <summary>Gets the worked minutes (the break excluded).</summary>
    [JsonPropertyName("worked_minutes")]
    public int WorkedMinutes { get; init; }

    /// <summary>Gets the minutes worked at night.</summary>
    [JsonPropertyName("night_minutes")]
    public int NightMinutes { get; init; }

    /// <summary>Gets the minutes worked on a Sunday.</summary>
    [JsonPropertyName("sunday_minutes")]
    public int SundayMinutes { get; init; }

    /// <summary>Gets the minutes worked on a public holiday.</summary>
    [JsonPropertyName("holiday_minutes")]
    public int HolidayMinutes { get; init; }

    /// <summary>Gets the minutes of on-call duty.</summary>
    [JsonPropertyName("on_call_minutes")]
    public int OnCallMinutes { get; init; }

    /// <summary>Gets the wage supplement of the night work, in percent.</summary>
    [JsonPropertyName("night_wage_surcharge_percent")]
    public decimal? NightWageSurchargePercent { get; init; }

    /// <summary>Gets the time compensation of regular night work, in minutes.</summary>
    [JsonPropertyName("night_time_compensation_minutes")]
    public int NightTimeCompensationMinutes { get; init; }

    /// <summary>Gets the wage supplement of the Sunday work, in percent.</summary>
    [JsonPropertyName("sunday_wage_surcharge_percent")]
    public decimal? SundayWageSurchargePercent { get; init; }

    /// <summary>Gets the wage supplement of the holiday work, in percent.</summary>
    [JsonPropertyName("holiday_wage_surcharge_percent")]
    public decimal? HolidayWageSurchargePercent { get; init; }

    /// <summary>Gets the wage supplement of the on-call duty, in percent.</summary>
    [JsonPropertyName("on_call_wage_surcharge_percent")]
    public decimal? OnCallWageSurchargePercent { get; init; }

    /// <summary>Gets the tags shown on the shift: night, sunday, holiday, on_call.</summary>
    [JsonPropertyName("tags")]
    public IReadOnlyList<string> Tags
    {
        get
        {
            var tags = new List<string>(4);
            AddWhen(tags, NightMinutes, "night");
            AddWhen(tags, SundayMinutes, "sunday");
            AddWhen(tags, HolidayMinutes, "holiday");
            AddWhen(tags, OnCallMinutes, "on_call");
            return tags;
        }
    }

    /// <summary>Creates a breakdown without any supplement.</summary>
    /// <param name="workedMinutes">The worked minutes.</param>
    /// <returns>The breakdown.</returns>
    public static RosterSurcharges None(int workedMinutes = 0) => new() { WorkedMinutes = workedMinutes };

    private static void AddWhen(List<string> tags, int minutes, string tag)
    {
        if (minutes > 0)
        {
            tags.Add(tag);
        }
    }
}
