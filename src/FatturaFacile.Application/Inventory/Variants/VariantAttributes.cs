// <copyright file="VariantAttributes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Variants;

/// <summary>
/// Shared handling of the "attributes" map of a variant request: option values (size, colour, ...) plus the optional
/// "discontinue_on_zero_stock" lifecycle flag, which may also be sent as a top-level field.
/// </summary>
public static class VariantAttributes
{
    /// <summary>
    /// The name of the lifecycle flag.
    /// </summary>
    public const string DiscontinueFlag = "discontinue_on_zero_stock";

    /// <summary>
    /// The maximum number of option attributes a variant combines.
    /// </summary>
    public const int MaxOptions = 5;

    /// <summary>
    /// The maximum length of an attribute name.
    /// </summary>
    public const int NameMaxLength = 50;

    /// <summary>
    /// The maximum length of an attribute value.
    /// </summary>
    public const int ValueMaxLength = 100;

    /// <summary>
    /// Reads the option attributes (size, colour, ...) of a request, trimmed and without the lifecycle flag.
    /// </summary>
    /// <param name="attributes">The attributes as sent.</param>
    /// <returns>The option attributes in the order sent.</returns>
    public static IReadOnlyDictionary<string, string> Options(IReadOnlyDictionary<string, JsonElement>? attributes)
    {
        var options = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (name, value) in attributes ?? new Dictionary<string, JsonElement>(StringComparer.Ordinal))
        {
            if (!string.Equals(name, DiscontinueFlag, StringComparison.Ordinal))
            {
                options[name.Trim()] = (ScalarText(value) ?? string.Empty).Trim();
            }
        }

        return options;
    }

    /// <summary>
    /// Reads the values of one attribute of a generation matrix, trimmed.
    /// </summary>
    /// <param name="values">The JSON array of the values, already validated.</param>
    /// <returns>The values.</returns>
    public static IReadOnlyList<string> MatrixValues(JsonElement values)
    {
        var list = new List<string>();
        using var elements = values.EnumerateArray();
        foreach (var value in elements)
        {
            list.Add((ScalarText(value) ?? string.Empty).Trim());
        }

        return list;
    }

    /// <summary>
    /// Reads the "discontinue_on_zero_stock" flag: the top-level field wins over the entry of the attributes map.
    /// </summary>
    /// <param name="topLevel">The top-level field.</param>
    /// <param name="attributes">The attributes as sent.</param>
    /// <returns>The flag, or <see langword="null"/> when the request does not mention it.</returns>
    public static bool? Flag(Optional<bool?> topLevel, IReadOnlyDictionary<string, JsonElement>? attributes) =>
        topLevel.HasValue ? topLevel.Value : FlagOf(attributes);

    /// <summary>
    /// Reads a boolean the way PHP "filter_var" does: true, false, 1, 0 and the texts "true", "false", "1", "0", "on", "off",
    /// "yes", "no". A JSON null is a valid "not set".
    /// </summary>
    /// <param name="value">The JSON value.</param>
    /// <param name="flag">The flag; <see langword="null"/> for a JSON null.</param>
    /// <returns>Whether the value is a valid boolean.</returns>
    public static bool TryReadFlag(JsonElement value, out bool? flag)
    {
        flag = value.ValueKind switch
        {
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.Number => NumberFlag(value.GetRawText()),
            JsonValueKind.String => TextFlag(value.GetString()),
            JsonValueKind.Undefined or JsonValueKind.Object or JsonValueKind.Array or JsonValueKind.Null => null,
            _ => null,
        };
        return flag is not null || value.ValueKind == JsonValueKind.Null;
    }

    /// <summary>
    /// The text of a scalar value (string or number); <see langword="null"/> for booleans, nulls, objects and arrays.
    /// </summary>
    /// <param name="value">The JSON value.</param>
    /// <returns>The text, if the value is a string or a number.</returns>
    public static string? ScalarText(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.String => value.GetString(),
        JsonValueKind.Number => value.GetRawText(),
        JsonValueKind.Undefined or JsonValueKind.Object or JsonValueKind.Array => null,
        JsonValueKind.True or JsonValueKind.False or JsonValueKind.Null => null,
        _ => null,
    };

    /// <summary>
    /// Whether a value is a usable attribute value: a non-empty text of at most 100 characters.
    /// </summary>
    /// <param name="value">The JSON value.</param>
    /// <returns><see langword="true"/> when the value is acceptable.</returns>
    public static bool IsValidValue(JsonElement value) =>
        ScalarText(value)?.Trim() is { Length: > 0 and <= ValueMaxLength };

    /// <summary>
    /// Whether an attribute name is usable: a non-empty text of at most 50 characters.
    /// </summary>
    /// <param name="name">The attribute name.</param>
    /// <returns><see langword="true"/> when the name is acceptable.</returns>
    public static bool IsValidName(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return name.Trim() is { Length: > 0 and <= NameMaxLength };
    }

    /// <summary>
    /// Validates the attributes map of a single variant: names, values, the flag and the number of combinable attributes.
    /// </summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="attributes">The attributes as sent.</param>
    /// <param name="context">The validation context the failures are added to.</param>
    /// <returns><see langword="true"/> when the attributes are valid.</returns>
    public static bool Validate<T>(IReadOnlyDictionary<string, JsonElement> attributes, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(attributes);
        ArgumentNullException.ThrowIfNull(context);
        var valid = true;
        var options = 0;
        foreach (var (name, value) in attributes)
        {
            if (string.Equals(name, DiscontinueFlag, StringComparison.Ordinal))
            {
                if (!TryReadFlag(value, out _))
                {
                    context.AddFailure("attributes." + DiscontinueFlag, "The " + DiscontinueFlag + " field must be true or false.");
                    valid = false;
                }

                continue;
            }

            options++;
            if (!IsValidName(name))
            {
                context.AddFailure("attributes", VariantMessages.AttributeNameInvalid);
                valid = false;
            }
            else if (!IsValidValue(value))
            {
                context.AddFailure("attributes." + name, VariantMessages.AttributeValueInvalid(name));
                valid = false;
            }
        }

        if (options == 0)
        {
            context.AddFailure("attributes", VariantMessages.AttributesRequired);
            return false;
        }

        if (options > MaxOptions)
        {
            context.AddFailure("attributes", VariantMessages.AttributesMax(MaxOptions));
            return false;
        }

        return valid;
    }

    private static bool? FlagOf(IReadOnlyDictionary<string, JsonElement>? attributes) =>
        attributes is not null && attributes.TryGetValue(DiscontinueFlag, out var raw) && TryReadFlag(raw, out var flag) ? flag : null;

    private static bool? NumberFlag(string number) => number switch
    {
        "1" => true,
        "0" => false,
        _ => null,
    };

    private static bool? TextFlag(string? text) => text?.Trim().ToLowerInvariant() switch
    {
        "1" or "true" or "on" or "yes" => true,
        "" => false,
        "0" or "false" or "off" or "no" => false,
        _ => null,
    };
}
