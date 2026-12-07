// <copyright file="LedgerQueryReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// Reads typed values from a query string and keeps the type errors under the field names (Laravel validated the query string with
/// the same rules as a body): a value that is not a UUID, a Y-m-d date, an integer or a number is reported, the rest is left to the
/// validator of the query.
/// </summary>
public sealed class LedgerQueryReader
{
    private const string DateFormat = "yyyy-MM-dd";

    private readonly IQueryCollection _query;
    private readonly Dictionary<string, IReadOnlyList<string>> _errors = [with(StringComparer.Ordinal)];

    /// <summary>
    /// Initializes a new instance of the <see cref="LedgerQueryReader"/> class.
    /// </summary>
    /// <param name="query">The query string.</param>
    public LedgerQueryReader(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        _query = query;
    }

    /// <summary>
    /// Gets the type errors found so far.
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> Errors => _errors;

    /// <summary>
    /// Reads a text value (trimmed; an empty value reads as missing).
    /// </summary>
    /// <param name="name">The parameter name.</param>
    /// <returns>The text, or <see langword="null"/>.</returns>
    public string? ReadString(string name)
    {
        var raw = Raw(name);
        return string.IsNullOrWhiteSpace(raw) ? null : raw.Trim();
    }

    /// <summary>
    /// Reads a UUID.
    /// </summary>
    /// <param name="name">The parameter name.</param>
    /// <returns>The UUID, or <see langword="null"/> when missing or not a UUID (then an error is kept).</returns>
    public Guid? ReadGuid(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        var text = ReadString(name);
        if (text is null)
        {
            return null;
        }

        if (Guid.TryParseExact(text, "D", out var parsed))
        {
            return parsed;
        }

        Fail(name, "must be a valid UUID.");
        return null;
    }

    /// <summary>
    /// Reads an integer.
    /// </summary>
    /// <param name="name">The parameter name.</param>
    /// <returns>The integer, or <see langword="null"/> when missing or not an integer (then an error is kept).</returns>
    public int? ReadInt(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        var text = ReadString(name);
        if (text is null)
        {
            return null;
        }

        if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed))
        {
            return parsed;
        }

        Fail(name, "must be an integer.");
        return null;
    }

    /// <summary>
    /// Reads a decimal number with a dot as the decimal separator.
    /// </summary>
    /// <param name="name">The parameter name.</param>
    /// <returns>The number, or <see langword="null"/> when missing or not a number (then an error is kept).</returns>
    public decimal? ReadDecimal(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        var text = ReadString(name);
        if (text is null)
        {
            return null;
        }

        if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed))
        {
            return parsed;
        }

        Fail(name, "must be a number.");
        return null;
    }

    /// <summary>
    /// Reads a Y-m-d date.
    /// </summary>
    /// <param name="name">The parameter name.</param>
    /// <returns>The date, or <see langword="null"/> when missing or malformed (then an error is kept).</returns>
    public DateOnly? ReadDate(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        var text = ReadString(name);
        if (text is null)
        {
            return null;
        }

        if (DateOnly.TryParseExact(text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
        {
            return parsed;
        }

        Fail(name, "must match the format Y-m-d.");
        return null;
    }

    /// <summary>
    /// Throws when a type error was found.
    /// </summary>
    /// <exception cref="RequestValidationException">At least one value has the wrong type.</exception>
    public void ThrowIfInvalid()
    {
        if (_errors.Count > 0)
        {
            throw new RequestValidationException(new Dictionary<string, IReadOnlyList<string>>(_errors, StringComparer.Ordinal));
        }
    }

    private string? Raw(string name) => _query.TryGetValue(name, out var values) ? values.ToString() : null;

    private void Fail(string name, string rule)
    {
        var label = name.Replace('_', ' ');
        _errors[name] = [$"The {label} field {rule}"];
    }
}
