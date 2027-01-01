// <copyright file="DockTime.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Time zone, parsing and storage helpers. Opening hours and calendar days are Swiss/Italian local time; instants are stored in UTC.</summary>
public static class DockTime
{
    /// <summary>Gets the zone.</summary>
    public static TimeZoneInfo Zone { get; } = TimeZoneInfo.FindSystemTimeZoneById("Europe/Zurich");

    /// <summary>Gets the json.</summary>
    public static JsonSerializerOptions Json { get; } = new(JsonSerializerDefaults.Web) { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Marks or converts an instant as UTC.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The result.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The kind of the instant is not a known one.</exception>
    public static DateTime Utc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        DateTimeKind.Unspecified => DateTime.SpecifyKind(value, DateTimeKind.Utc),
        _ => throw new ArgumentOutOfRangeException(nameof(value)),
    };

    /// <summary>Marks or converts an instant as UTC.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The result.</returns>
    public static DateTime? Utc(DateTime? value) => value is { } v ? Utc(v) : null;

    /// <summary>Returns the local calendar day of an instant.</summary>
    /// <param name="instant">The instant.</param>
    /// <returns>The result.</returns>
    public static DateOnly Day(DateTime instant) => DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(Utc(instant), Zone));

    /// <summary>Converts a local day and "HH:mm" time to the UTC instant.</summary>
    /// <param name="day">The day.</param>
    /// <param name="time">The time.</param>
    /// <returns>The result.</returns>
    public static DateTime At(DateOnly day, string time) =>
        TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(day.ToDateTime(TimeOnly.ParseExact(time, "HH:mm", CultureInfo.InvariantCulture)), DateTimeKind.Unspecified), Zone);

    /// <summary>Parses a "yyyy-MM-dd" day.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The result.</returns>
    public static DateOnly? ParseDay(string? text) =>
        DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;

    /// <summary>Reads a stored JSON value.</summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="json">The json.</param>
    /// <returns>The result.</returns>
    public static T? Read<T>(string? json)
        where T : class => string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<T>(json, Json);

    /// <summary>Reads a stored JSON list of texts.</summary>
    /// <param name="json">The json.</param>
    /// <returns>The result.</returns>
    public static IReadOnlyList<string> ReadList(string? json) => Read<List<string>>(json) ?? [];

    /// <summary>Serializes a value to its stored JSON form.</summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns>The result.</returns>
    public static string Write<T>(T value) => JsonSerializer.Serialize(value, Json);
}
