// <copyright file="AttendanceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Api.Attendance;

/// <summary>Reads the query string of the attendance endpoints.</summary>
public static class AttendanceQuery
{
    private const string DateFormat = "yyyy-MM-dd";

    /// <summary>Reads a text.</summary>
    /// <param name="query">The query string.</param>
    /// <param name="key">The name.</param>
    /// <returns>The text, null when missing or empty.</returns>
    public static string? Text(IQueryCollection query, string key)
    {
        ArgumentNullException.ThrowIfNull(query);
        var raw = query[key].ToString();
        return raw.Length == 0 ? null : raw;
    }

    /// <summary>Reads a UUID.</summary>
    /// <param name="query">The query string.</param>
    /// <param name="key">The name.</param>
    /// <returns>The UUID, null when missing.</returns>
    /// <exception cref="RequestValidationException">The value is not a UUID.</exception>
    public static Guid? Uuid(IQueryCollection query, string key) =>
        Text(query, key) is { } raw ? ParseGuid(raw, key) : null;

    /// <summary>Reads a day.</summary>
    /// <param name="query">The query string.</param>
    /// <param name="key">The name.</param>
    /// <returns>The day, null when missing.</returns>
    /// <exception cref="RequestValidationException">The value is not a day.</exception>
    public static DateOnly? Day(IQueryCollection query, string key) =>
        Text(query, key) is { } raw ? ParseDay(raw, key) : null;

    /// <summary>Reads a whole number.</summary>
    /// <param name="query">The query string.</param>
    /// <param name="key">The name.</param>
    /// <returns>The number, null when missing.</returns>
    /// <exception cref="RequestValidationException">The value is not a whole number.</exception>
    public static int? Number(IQueryCollection query, string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        return Text(query, key) is { } raw ? ParseNumber(raw, key) : null;
    }

    /// <summary>Parses a UUID of the route.</summary>
    /// <param name="raw">The text.</param>
    /// <param name="key">The name, for the error.</param>
    /// <returns>The UUID.</returns>
    /// <exception cref="RequestValidationException">The text is not a UUID.</exception>
    public static Guid ParseGuid(string raw, string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        return Guid.TryParseExact(raw, "D", out var parsed) ? parsed : throw Invalid(key, $"The {key.Replace('_', ' ')} field must be a valid UUID.");
    }

    /// <summary>Parses a day of the route.</summary>
    /// <param name="raw">The text.</param>
    /// <param name="key">The name, for the error.</param>
    /// <returns>The day.</returns>
    /// <exception cref="RequestValidationException">The text is not a day.</exception>
    public static DateOnly ParseDay(string raw, string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        return DateOnly.TryParseExact(raw, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed) ? parsed : throw Invalid(key, $"The {key.Replace('_', ' ')} field must match the format Y-m-d.");
    }

    private static int ParseNumber(string raw, string key) =>
        int.TryParse(raw, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var parsed) ? parsed : throw Invalid(key, $"The {key.Replace('_', ' ')} field must be an integer.");

    private static RequestValidationException Invalid(string field, string message) =>
        new(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [field] = [message] });
}
