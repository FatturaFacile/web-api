// <copyright file="DraftReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net.Mail;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.AiCognitive.Executors;

/// <summary>
/// Reads the payload of a draft the way the Laravel executor validates it: whatever fails goes back to the reviewer as a readable
/// message, so a half-understood e-mail never becomes a broken record. Every field is read before the problems are reported, so the
/// reviewer sees all of them at once.
/// </summary>
/// <param name="payload">The payload.</param>
public sealed class DraftReader(JsonObject payload)
{
    private const decimal MinimumQuantity = 0.0001m;

    private readonly List<string> _problems = [];

    /// <summary>Reads a required UUID.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The identifier; empty when it is missing or invalid.</returns>
    public Guid RequiredGuid(string field)
    {
        ArgumentNullException.ThrowIfNull(field);
        var text = ScalarText(payload[field]);
        if (string.IsNullOrWhiteSpace(text))
        {
            _problems.Add($"The {Label(field)} field is required.");
            return Guid.Empty;
        }

        if (Guid.TryParse(text, out var id))
        {
            return id;
        }

        _problems.Add($"The {Label(field)} field must be a valid UUID.");
        return Guid.Empty;
    }

    /// <summary>Reads an optional text.</summary>
    /// <param name="field">The field.</param>
    /// <param name="max">The most characters.</param>
    /// <returns>The text; <see langword="null"/> when it is missing or blank.</returns>
    public string? Text(string field, int max) => Text(payload[field], field, max);

    /// <summary>Reads an optional currency code of three letters.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The code; <see langword="null"/> when it is missing.</returns>
    public string? Currency(string field)
    {
        ArgumentNullException.ThrowIfNull(field);
        var code = Text(field, 3);
        if (code is null || code.Length == 3)
        {
            return code?.ToUpperInvariant();
        }

        _problems.Add($"The {Label(field)} field must be 3 characters.");
        return null;
    }

    /// <summary>Reads an optional two-letter code.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The code; <see langword="null"/> when it is missing.</returns>
    public string? TwoLetters(string field)
    {
        ArgumentNullException.ThrowIfNull(field);
        var code = Text(field, 2);
        if (code is null || code.Length == 2)
        {
            return code?.ToUpperInvariant();
        }

        _problems.Add($"The {Label(field)} field must be 2 characters.");
        return null;
    }

    /// <summary>Reads an optional e-mail address.</summary>
    /// <param name="field">The field.</param>
    /// <param name="max">The most characters.</param>
    /// <returns>The address; <see langword="null"/> when it is missing.</returns>
    public string? Email(string field, int max)
    {
        ArgumentNullException.ThrowIfNull(field);
        var address = Text(field, max);
        if (address is null || (MailAddress.TryCreate(address, out var parsed) && string.Equals(parsed.Address, address, StringComparison.Ordinal)))
        {
            return address;
        }

        _problems.Add($"The {Label(field)} field must be a valid email address.");
        return null;
    }

    /// <summary>Reads an optional day, "yyyy-MM-dd".</summary>
    /// <param name="field">The field.</param>
    /// <returns>The day; <see langword="null"/> when it is missing.</returns>
    public DateOnly? Day(string field)
    {
        ArgumentNullException.ThrowIfNull(field);
        var text = Text(field, 10);
        if (text is null)
        {
            return null;
        }

        if (DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day))
        {
            return day;
        }

        _problems.Add($"The {Label(field)} field must be a valid date.");
        return null;
    }

    /// <summary>Reads an optional choice.</summary>
    /// <param name="field">The field.</param>
    /// <param name="allowed">The allowed values.</param>
    /// <returns>The value; <see langword="null"/> when it is missing.</returns>
    public string? Choice(string field, IReadOnlyList<string> allowed)
    {
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(allowed);
        var value = Text(field, 50);
        if (value is null || allowed.Contains(value, StringComparer.Ordinal))
        {
            return value;
        }

        _problems.Add($"The selected {Label(field)} is invalid.");
        return null;
    }

    /// <summary>Reads the lines of a draft.</summary>
    /// <param name="field">The field holding the lines ("items" or "lines").</param>
    /// <param name="quantityField">The field of a line holding the quantity.</param>
    /// <param name="max">The most lines.</param>
    /// <returns>The lines that passed the checks.</returns>
    public IReadOnlyList<DraftLine> Lines(string field, string quantityField, int max)
    {
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(quantityField);
        var lines = new List<DraftLine>();
        if (payload[field] is not JsonArray items || items.Count == 0)
        {
            _problems.Add($"The {Label(field)} field is required.");
            return lines;
        }

        if (items.Count > max)
        {
            _problems.Add($"The {Label(field)} field must not have more than {max.ToString(CultureInfo.InvariantCulture)} items.");
        }

        for (var index = 0; index < Math.Min(items.Count, max); index++)
        {
            var line = ReadLine(items[index] as JsonObject, $"{field}.{index.ToString(CultureInfo.InvariantCulture)}", quantityField);
            if (line is not null)
            {
                lines.Add(line);
            }
        }

        return lines;
    }

    /// <summary>Reports a field that is required unless another one is filled.</summary>
    /// <param name="field">The field.</param>
    /// <param name="other">The other field.</param>
    public void RequiredWithout(string field, string other)
    {
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(other);
        if (string.IsNullOrWhiteSpace(ScalarText(payload[field])) && string.IsNullOrWhiteSpace(ScalarText(payload[other])))
        {
            _problems.Add($"The {Label(field)} field is required when {Label(other)} is not present.");
        }
    }

    /// <summary>Reports a problem the reader cannot see on its own.</summary>
    /// <param name="problem">The problem.</param>
    public void Report(string problem)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(problem);
        _problems.Add(problem);
    }

    /// <summary>Refuses the payload when any field had a problem.</summary>
    /// <exception cref="BusinessRuleViolationException">The proposal is incomplete.</exception>
    public void Complete()
    {
        if (_problems.Count > 0)
        {
            throw AiCognitiveErrors.Incomplete(string.Join(' ', _problems));
        }
    }

    private static string Label(string field) => field.Replace('_', ' ');

    private static string? ScalarText(JsonNode? node) => node is JsonValue value ? ScalarOf(value) : null;

    private static string? ScalarOf(JsonValue value) => value.TryGetValue<string>(out var text) ? text.Trim() : NonString(value);

    private static string? NonString(JsonValue value) =>
        value.GetValueKind() is JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False ? value.ToJsonString() : null;

    private string? Text(JsonNode? node, string field, int max)
    {
        if (node is null)
        {
            return null;
        }

        var text = ScalarText(node);
        if (text is null)
        {
            _problems.Add($"The {Label(field)} field must be a string.");
            return null;
        }

        if (text.Length == 0)
        {
            return null;
        }

        if (text.Length > max)
        {
            _problems.Add($"The {Label(field)} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.");
            return null;
        }

        return text;
    }

    private decimal? Number(JsonNode? node, string field, decimal minimum, decimal? maximum)
    {
        var text = ScalarText(node);
        if (string.IsNullOrEmpty(text))
        {
            _problems.Add($"The {Label(field)} field is required.");
            return null;
        }

        if (!AiText.TryNumber(text, out var number))
        {
            _problems.Add($"The {Label(field)} field must be a number.");
            return null;
        }

        if (number < minimum)
        {
            _problems.Add($"The {Label(field)} field must be at least {minimum.ToString(CultureInfo.InvariantCulture)}.");
            return null;
        }

        if (maximum is { } limit && number > limit)
        {
            _problems.Add($"The {Label(field)} field must not be greater than {limit.ToString(CultureInfo.InvariantCulture)}.");
            return null;
        }

        return number;
    }

    private DraftLine? ReadLine(JsonObject? line, string path, string quantityField)
    {
        if (line is null)
        {
            _problems.Add($"The {Label(path)} field must be an array.");
            return null;
        }

        var before = _problems.Count;
        var description = Text(line["description"], path + ".description", 255);
        if (description is null && _problems.Count == before)
        {
            _problems.Add($"The {Label(path)}.description field is required.");
        }

        var quantity = Number(line[quantityField] ?? line["quantity"], $"{path}.{quantityField}", MinimumQuantity, maximum: null);
        var unitPrice = Number(line["unit_price"], path + ".unit_price", 0m, maximum: null);
        var taxRate = Number(line["tax_rate"], path + ".tax_rate", 0m, 100m);
        var uom = Text(line["uom"], path + ".uom", 20);
        if (description is null || quantity is null || unitPrice is null || taxRate is null)
        {
            return null;
        }

#pragma warning disable RCS1124 // Returning the creation directly would be read as a simplifiable if statement.
        var draft = new DraftLine(description, quantity.Value, unitPrice.Value, taxRate.Value, uom);
#pragma warning restore RCS1124
        return draft;
    }
}
