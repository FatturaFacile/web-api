// <copyright file="QueryReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Api.Operations;

/// <summary>Reads typed values from the query string; a value of the wrong type is a validation error worded like Laravel.</summary>
/// <param name="query">The query string.</param>
public sealed class QueryReader(IQueryCollection query)
{
    private const string DateFormat = "yyyy-MM-dd";

    /// <summary>Reads a text.</summary>
    /// <param name="key">The parameter.</param>
    /// <returns>The trimmed text, or <see langword="null"/> when it is missing or blank.</returns>
    public string? ReadText(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        var raw = query[key].ToString().Trim();
        return raw.Length == 0 ? null : raw;
    }

    /// <summary>Reads a UUID.</summary>
    /// <param name="key">The parameter.</param>
    /// <returns>The UUID, or <see langword="null"/> when the parameter is missing.</returns>
    public Guid? ReadGuid(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        return Read<Guid>(key, raw => Guid.TryParseExact(raw, "D", out var parsed) ? parsed : null, $"The {key.Replace('_', ' ')} field must be a valid UUID.");
    }

    /// <summary>Reads an integer.</summary>
    /// <param name="key">The parameter.</param>
    /// <returns>The integer, or <see langword="null"/> when the parameter is missing.</returns>
    public int? ReadInt(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        return Read<int>(key, raw => int.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out var parsed) ? parsed : null, $"The {key.Replace('_', ' ')} field must be an integer.");
    }

    /// <summary>Reads a decimal number.</summary>
    /// <param name="key">The parameter.</param>
    /// <returns>The number, or <see langword="null"/> when the parameter is missing.</returns>
    public decimal? ReadDecimal(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        return Read<decimal>(key, raw => decimal.TryParse(raw, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var parsed) ? parsed : null, $"The {key.Replace('_', ' ')} field must be a number.");
    }

    /// <summary>Reads a day, as yyyy-MM-dd.</summary>
    /// <param name="key">The parameter.</param>
    /// <returns>The day, or <see langword="null"/> when the parameter is missing.</returns>
    public DateOnly? ReadDate(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        return Read<DateOnly>(key, raw => DateOnly.TryParseExact(raw, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed) ? parsed : null, $"The {key.Replace('_', ' ')} field must match the format Y-m-d.");
    }

    private T? Read<T>(string key, Func<string, T?> parse, string message)
        where T : struct
    {
        var raw = query[key].ToString();
        var parsed = parse(raw);
        return raw.Length == 0 || parsed is not null
            ? parsed
            : throw new RequestValidationException(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [key] = [message] });
    }
}
