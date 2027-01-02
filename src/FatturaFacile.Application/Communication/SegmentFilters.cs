// <copyright file="SegmentFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Communication;

/// <summary>Reads and applies the stored conditions of a segment; only listed fields and operators are accepted.</summary>
public static class SegmentFilters
{
    /// <summary>The field of a consent condition.</summary>
    public const string Consent = "consent";

    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    private static readonly Dictionary<string, Func<Contact, object?>> Fields = new(StringComparer.Ordinal)
    {
        ["type"] = c => c.Type,
        ["country"] = c => c.Country,
        ["company_name"] = c => c.CompanyName,
        ["first_name"] = c => c.FirstName,
        ["last_name"] = c => c.LastName,
        ["email"] = c => c.Email,
        ["phone"] = c => c.Phone,
        ["vat_number"] = c => c.VatNumber,
        ["fiscal_code"] = c => c.FiscalCode,
        ["document_language"] = c => c.DocumentLanguage,
        ["created_at"] = c => c.CreatedAt,
    };

    private static readonly string[] Operators = ["eq", "neq", "contains", "starts_with", "in", "gte", "lte", "is_null", "not_null"];

    /// <summary>Reads the conditions of a segment.</summary>
    /// <param name="json">The stored JSON array.</param>
    /// <returns>The conditions.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">A condition is not supported.</exception>
    public static IReadOnlyList<SegmentFilter> Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        List<SegmentFilter?>? filters;
        try
        {
            filters = JsonSerializer.Deserialize<List<SegmentFilter?>>(json, Options);
        }
        catch (JsonException)
        {
            throw CommunicationErrors.InvalidSegment();
        }

        return filters?.TrueForAll(IsSupported) != false
            ? [.. (filters ?? []).OfType<SegmentFilter>()]
            : throw CommunicationErrors.InvalidSegment();
    }

    /// <summary>Tells whether a contact meets a field condition.</summary>
    /// <param name="contact">The contact.</param>
    /// <param name="filter">A supported condition that is not a consent one.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    public static bool Matches(Contact contact, SegmentFilter filter)
    {
        ArgumentNullException.ThrowIfNull(contact);
        ArgumentNullException.ThrowIfNull(filter);
        return Matches(Fields[filter.Field!](contact), filter);
    }

    /// <summary>Compares a value with a filter: numbers as numbers, everything else as text.</summary>
    /// <param name="actual">The value of the record.</param>
    /// <param name="filter">The filter.</param>
    /// <returns><see langword="true"/> when the value passes.</returns>
    public static bool Matches(object? actual, SegmentFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        var text = actual switch
        {
            null => null,
            DateTime at => at.ToString("O", CultureInfo.InvariantCulture),
            _ => actual.ToString(),
        };
        var expected = Text(filter.Value);
        return filter.Operator switch
        {
            "is_null" => text is null,
            "not_null" => text is not null,
            "neq" => text is null || !string.Equals(text, expected, StringComparison.Ordinal),
            _ when text is null || (expected is null && filter.Value.ValueKind != JsonValueKind.Array) => false,
            "eq" => string.Equals(text, expected, StringComparison.Ordinal),
            "contains" => text.Contains(expected!, StringComparison.OrdinalIgnoreCase),
            "starts_with" => text.StartsWith(expected!, StringComparison.OrdinalIgnoreCase),
            "in" => Choices(filter.Value).Contains(text, StringComparer.Ordinal),
            "gte" => Compare(actual, text, expected!) >= 0,
            "lte" => Compare(actual, text, expected!) <= 0,
            _ => false,
        };
    }

    private static int Compare(object? actual, string text, string expected) =>
        actual is int or decimal && decimal.TryParse(expected, NumberStyles.Number, CultureInfo.InvariantCulture, out var number)
            ? Convert.ToDecimal(actual, CultureInfo.InvariantCulture).CompareTo(number)
            : string.CompareOrdinal(text, expected);

    private static string? Text(JsonElement value) =>
        value.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null or JsonValueKind.Array or JsonValueKind.Object ? null : value.ToString();

    private static IEnumerable<string> Choices(JsonElement value) => value.ValueKind == JsonValueKind.Array
        ? Enumerable.Range(0, value.GetArrayLength()).Select(i => value[i].ToString())
        : value.ToString().Split(',', StringSplitOptions.TrimEntries);

    private static bool IsConsentChannel(string channel) =>
        string.Equals(channel, CommunicationChannelCodes.Email, StringComparison.Ordinal) || string.Equals(channel, CommunicationChannelCodes.Sms, StringComparison.Ordinal);

    private static bool IsSupported(SegmentFilter? filter) => filter switch
    {
        null => false,
        { Field: Consent } => IsConsentChannel(filter.Channel ?? CommunicationChannelCodes.Email)
            && CampaignPurposes.Consented.Contains(filter.Purpose ?? CampaignPurposes.Marketing, StringComparer.Ordinal),
        _ => filter.Field is not null && Fields.ContainsKey(filter.Field) && Operators.Contains(filter.Operator, StringComparer.Ordinal),
    };
}
