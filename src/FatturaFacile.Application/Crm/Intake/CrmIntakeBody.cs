// <copyright file="CrmIntakeBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Crm.Intake;

/// <summary>Reads JSON and form encoded deliveries as one object.</summary>
public static class CrmIntakeBody
{
    /// <summary>Parses a body.</summary>
    /// <param name="call">The delivery.</param>
    /// <returns>The fields.</returns>
    /// <exception cref="FieldRuleViolationException">The body is not a JSON object or a form.</exception>
    public static IReadOnlyDictionary<string, JsonElement> Parse(CrmIntakeCall call)
    {
        ArgumentNullException.ThrowIfNull(call);
        if (call.ContentType?.StartsWith("application/x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase) == true)
        {
            var form = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
            foreach (var pair in call.Body.Split('&', StringSplitOptions.RemoveEmptyEntries))
            {
                var parts = pair.Split('=', 2);
                form[Decode(parts[0])] = Element(parts.Length > 1 ? Decode(parts[1]) : string.Empty);
            }

            return form;
        }

        try
        {
            using var document = JsonDocument.Parse(call.Body);
            if (document.RootElement.ValueKind == JsonValueKind.Object)
            {
                var fields = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
                using var properties = document.RootElement.EnumerateObject();
                foreach (var property in properties)
                {
                    fields[property.Name] = property.Value.Clone();
                }

                return fields;
            }
        }
        catch (JsonException)
        {
            throw Invalid();
        }

        throw Invalid();
    }

    /// <summary>Reads a scalar as text.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The trimmed text, or null for an empty or composite value.</returns>
    public static string? Text(JsonElement value)
    {
        var text = value.ValueKind switch
        {
            JsonValueKind.String => value.GetString()?.Trim(),
            JsonValueKind.Number => value.GetRawText(),
            JsonValueKind.True => "true",
            JsonValueKind.False => "false",
            JsonValueKind.Array when value.GetArrayLength() > 0 => Text(value[0]),
            JsonValueKind.Array or JsonValueKind.Object or JsonValueKind.Null or JsonValueKind.Undefined => null,
            _ => null,
        };
        return string.IsNullOrEmpty(text) ? null : text;
    }

    private static JsonElement Element(string value) => JsonSerializer.SerializeToElement(value);

    private static string Decode(string value) => Uri.UnescapeDataString(value.Replace('+', ' '));

    private static FieldRuleViolationException Invalid() => new("crm_webhook_body", "payload", "The body is not a JSON object or a form.");
}
