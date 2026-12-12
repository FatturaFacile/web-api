// <copyright file="WmsJsonRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.Common;

/// <summary>
/// The rules of the structured (JSON object) fields of the WMS forms, worded like the Laravel nested rules ("config.action").
/// </summary>
public static class WmsJsonRules
{
    /// <summary>
    /// Checks that a structured field is an object (an empty array is the empty object) and returns it.
    /// </summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    /// <returns>The object, or null when the field is not sent, is null, is empty or is not an object.</returns>
    public static JsonElement? ObjectOf(ICollection<ValidationFailure> failures, string field, Optional<JsonElement?> value)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return value.Value is { } element ? ObjectOrReject(failures, field, element) : null;
    }

    /// <summary>Checks an optional string property of an object.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="path">The path of the owner ("config").</param>
    /// <param name="owner">The object.</param>
    /// <param name="key">The property name.</param>
    /// <param name="maxLength">The longest text.</param>
    public static void Text(ICollection<ValidationFailure> failures, string path, JsonElement owner, string key, int maxLength)
    {
        if (!TryGet(owner, key, out var value))
        {
            return;
        }

        var field = path + "." + key;
        if (value.ValueKind != JsonValueKind.String)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a string.");
        }
        else if (value.GetString()!.Length > maxLength)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must not be greater than {maxLength.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    /// <summary>Checks an optional string property of an object that must be one of a list.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="path">The path of the owner.</param>
    /// <param name="owner">The object.</param>
    /// <param name="key">The property name.</param>
    /// <param name="allowed">The accepted values.</param>
    public static void OneOf(ICollection<ValidationFailure> failures, string path, JsonElement owner, string key, IReadOnlyList<string> allowed)
    {
        ArgumentNullException.ThrowIfNull(allowed);
        if (!TryGet(owner, key, out var value))
        {
            return;
        }

        if (value.ValueKind != JsonValueKind.String || !allowed.Contains(value.GetString(), StringComparer.Ordinal))
        {
            var field = path + "." + key;
            ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
        }
    }

    /// <summary>Checks an optional whole number property of an object.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="path">The path of the owner.</param>
    /// <param name="owner">The object.</param>
    /// <param name="key">The property name.</param>
    /// <param name="min">The lowest value.</param>
    /// <param name="max">The highest value, or null for no limit.</param>
    public static void Whole(ICollection<ValidationFailure> failures, string path, JsonElement owner, string key, int min, int? max)
    {
        if (TryGet(owner, key, out var value))
        {
            Whole(failures, path + "." + key, value, min, max);
        }
    }

    /// <summary>Checks a whole number value.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    /// <param name="min">The lowest value.</param>
    /// <param name="max">The highest value, or null for no limit.</param>
    public static void Whole(ICollection<ValidationFailure> failures, string field, JsonElement value, int min, int? max)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out var number))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be an integer.");
        }
        else if (number < min || (max is { } high && number > high))
        {
            var range = max is { } top
                ? $"between {min.ToString(CultureInfo.InvariantCulture)} and {top.ToString(CultureInfo.InvariantCulture)}"
                : $"at least {min.ToString(CultureInfo.InvariantCulture)}";
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be {range}.");
        }
    }

    /// <summary>Checks an optional boolean property of an object.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="path">The path of the owner.</param>
    /// <param name="owner">The object.</param>
    /// <param name="key">The property name.</param>
    public static void Boolean(ICollection<ValidationFailure> failures, string path, JsonElement owner, string key)
    {
        if (TryGet(owner, key, out var value) && value.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
        {
            var field = path + "." + key;
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be true or false.");
        }
    }

    /// <summary>Reads a property that is present and not null.</summary>
    /// <param name="owner">The object.</param>
    /// <param name="key">The property name.</param>
    /// <param name="value">The value.</param>
    /// <returns>True when the property is present and not null.</returns>
    public static bool TryGet(JsonElement owner, string key, out JsonElement value)
    {
        if (owner.ValueKind == JsonValueKind.Object && owner.TryGetProperty(key, out value) && value.ValueKind != JsonValueKind.Null)
        {
            return true;
        }

        value = default;
        return false;
    }

    private static JsonElement? ObjectOrReject(ICollection<ValidationFailure> failures, string field, JsonElement element) =>
        element.ValueKind == JsonValueKind.Object ? element : EmptyOrReject(failures, field, element);

    private static JsonElement? EmptyOrReject(ICollection<ValidationFailure> failures, string field, JsonElement element) =>
        element.ValueKind == JsonValueKind.Array && element.GetArrayLength() == 0 ? null : Reject(failures, field);

    private static JsonElement? Reject(ICollection<ValidationFailure> failures, string field)
    {
        ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be an array.");
        return null;
    }
}
