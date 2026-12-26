// <copyright file="CustomFieldValueProcessor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using FatturaFacile.Application.CustomFields.Formula;
using FatturaFacile.Domain.CustomFields;

namespace FatturaFacile.Application.CustomFields;

/// <summary>
/// Validates the values sent for a record against the active definitions and turns them into the stored shape: an
/// update merges into the stored values, an empty value clears a field and formulas are always computed here.
/// </summary>
public static class CustomFieldValueProcessor
{
    private const string Root = "custom_fields";
    private const int DefaultMaxLength = 2000;
    private const double LargestNumber = 1e15;

    /// <summary>Checks the submitted values.</summary>
    /// <param name="definitions">The active definitions of the entity.</param>
    /// <param name="standard">The standard fields of the record.</param>
    /// <param name="stored">The values the record has.</param>
    /// <param name="submitted">The values of the request.</param>
    /// <param name="referenceExists">Tells whether a reference target holds a record of the company.</param>
    /// <returns>The refused values.</returns>
    public static IReadOnlyList<CustomFieldValueError> Check(
        IReadOnlyList<CustomFieldDefinition> definitions,
        IReadOnlyDictionary<string, object?> standard,
        IReadOnlyDictionary<string, object?> stored,
        IReadOnlyDictionary<string, object?> submitted,
        Func<string, string, bool> referenceExists)
    {
        ArgumentNullException.ThrowIfNull(definitions);
        ArgumentNullException.ThrowIfNull(standard);
        ArgumentNullException.ThrowIfNull(stored);
        ArgumentNullException.ThrowIfNull(submitted);
        ArgumentNullException.ThrowIfNull(referenceExists);
        var errors = new List<CustomFieldValueError>();
        var known = definitions.Select(d => d.Key).ToHashSet(StringComparer.Ordinal);

        // A stored key without active definition (archived field) may be sent back unchanged: it is ignored, not refused.
        errors.AddRange(submitted.Keys
            .Where(key => !known.Contains(key) && !stored.ContainsKey(key))
            .Select(key => new CustomFieldValueError(Root, "unknown_custom_field", IsRule: false, key)));

        var merged = Merge(stored, submitted);
        var context = Context(standard, merged);
        foreach (var definition in definitions.Where(d => !IsComputed(d)))
        {
            var path = Root + "." + definition.Key;
            var visible = ConditionEvaluator.Passes(CustomFieldJson.Parse(definition.VisibilityRuleJson), context);
            var required = visible
                && (definition.IsRequired
                    || (CustomFieldJson.Parse(definition.RequiredRuleJson) is { } rule && ConditionEvaluator.Passes(rule, context)));
            if (required && CustomFieldScalars.IsEmpty(merged.GetValueOrDefault(definition.Key)))
            {
                errors.Add(new CustomFieldValueError(path, "required", IsRule: true, definition.Label));
            }
            else if (submitted.TryGetValue(definition.Key, out var value) && !CustomFieldScalars.IsEmpty(value))
            {
                errors.AddRange(CheckType(definition, path, value!, referenceExists));
            }
        }

        return errors;
    }

    /// <summary>Builds the values to store from accepted values.</summary>
    /// <param name="definitions">The active definitions of the entity.</param>
    /// <param name="standard">The standard fields of the record.</param>
    /// <param name="stored">The values the record has.</param>
    /// <param name="submitted">The values of the request.</param>
    /// <returns>Every value of the record.</returns>
    public static IReadOnlyDictionary<string, object?> Apply(
        IReadOnlyList<CustomFieldDefinition> definitions,
        IReadOnlyDictionary<string, object?> standard,
        IReadOnlyDictionary<string, object?> stored,
        IReadOnlyDictionary<string, object?> submitted)
    {
        ArgumentNullException.ThrowIfNull(definitions);
        ArgumentNullException.ThrowIfNull(standard);
        ArgumentNullException.ThrowIfNull(stored);
        ArgumentNullException.ThrowIfNull(submitted);
        var values = Merge(stored, submitted);
        foreach (var definition in definitions)
        {
            if (!IsComputed(definition) && values.TryGetValue(definition.Key, out var value) && submitted.ContainsKey(definition.Key))
            {
                values[definition.Key] = Cast(definition, value!);
            }
        }

        var formulas = definitions.Where(IsComputed).ToList();

        // Formulas may read each other: evaluate in passes until nothing changes (loops are refused at definition time).
        for (var pass = 0; pass <= formulas.Count; pass++)
        {
            var changed = false;
            foreach (var definition in formulas)
            {
                var result = Evaluate(definition, Context(standard, values));
                changed |= !Equals(values.GetValueOrDefault(definition.Key), result);
                if (result is null)
                {
                    _ = values.Remove(definition.Key);
                }
                else
                {
                    values[definition.Key] = result;
                }
            }

            if (!changed)
            {
                break;
            }
        }

        return values;
    }

    /// <summary>Builds what formulas and rules read.</summary>
    /// <param name="standard">The standard fields.</param>
    /// <param name="custom">The custom values.</param>
    /// <returns>The standard fields, the custom fields they do not shadow and the custom map under "custom".</returns>
    public static IReadOnlyDictionary<string, object?> Context(IReadOnlyDictionary<string, object?> standard, IReadOnlyDictionary<string, object?> custom)
    {
        ArgumentNullException.ThrowIfNull(standard);
        ArgumentNullException.ThrowIfNull(custom);
        var context = new Dictionary<string, object?>(standard, StringComparer.Ordinal);
        foreach (var (key, value) in custom)
        {
            _ = context.TryAdd(key, value);
        }

        context["custom"] = new Dictionary<string, object?>(custom, StringComparer.Ordinal);
        return context;
    }

    private static Dictionary<string, object?> Merge(IReadOnlyDictionary<string, object?> stored, IReadOnlyDictionary<string, object?> submitted)
    {
        var merged = new Dictionary<string, object?>(stored, StringComparer.Ordinal);
        foreach (var (key, value) in submitted)
        {
            if (CustomFieldScalars.IsEmpty(value))
            {
                _ = merged.Remove(key);
            }
            else
            {
                merged[key] = value;
            }
        }

        return merged;
    }

    private static bool IsComputed(CustomFieldDefinition definition) => string.Equals(definition.Type, CustomFieldTypes.Formula, StringComparison.Ordinal);

    private static object? Evaluate(CustomFieldDefinition definition, IReadOnlyDictionary<string, object?> context)
    {
        var config = CustomFieldJson.ParseObject(definition.ConfigJson);
        object? result;
        try
        {
            result = FormulaValues.Normalize(FormulaParser.Parse(Setting(config, "expression") ?? string.Empty).Compute(context));
        }
        catch (FormulaException)
        {
            return null;
        }

        return result is long or double && Number(config, "precision") is { } precision
            ? CustomFieldScalars.Whole(Math.Round(Convert.ToDouble(result, CultureInfo.InvariantCulture), (int)precision, MidpointRounding.AwayFromZero))
            : result;
    }

    private static object? Cast(CustomFieldDefinition definition, object value)
    {
        switch (definition.Type)
        {
            case CustomFieldTypes.Number:
                var precision = (int)(Number(CustomFieldJson.ParseObject(definition.ConfigJson), "precision") ?? 0d);
                return CustomFieldScalars.TryNumber(value, out var number)
                    ? CustomFieldScalars.Whole(Math.Round(number, precision, MidpointRounding.AwayFromZero))
                    : null;
            case CustomFieldTypes.Boolean:
                return AsBoolean(value);
            case CustomFieldTypes.Multiselect:
                var items = value as IReadOnlyList<object?> ?? [value];
                return (List<object?>)[.. items.Select(CustomFieldScalars.Text).Distinct(StringComparer.Ordinal)];
            default:
                return CustomFieldScalars.Text(value);
        }
    }

    private static bool? AsBoolean(object value) => value switch
    {
        bool flag => flag,
        _ => CustomFieldScalars.Text(value) switch
        {
            "1" => true,
            "0" => false,
            _ => null,
        },
    };

    private static IEnumerable<CustomFieldValueError> CheckType(
        CustomFieldDefinition definition,
        string path,
        object value,
        Func<string, string, bool> referenceExists)
    {
        var config = CustomFieldJson.ParseObject(definition.ConfigJson);
        if (string.Equals(definition.Type, CustomFieldTypes.Multiselect, StringComparison.Ordinal))
        {
            if (value is not IReadOnlyList<object?> items)
            {
                return [new CustomFieldValueError(path, "array", IsRule: true, definition.Label)];
            }

            var options = Options(config);
            return items
                .Select((item, index) => item is string text && options.Contains(text)
                    ? null
                    : new CustomFieldValueError(path + "." + index.ToString(CultureInfo.InvariantCulture), "in", IsRule: true, definition.Label))
                .OfType<CustomFieldValueError>()
                .ToList();
        }

        var broken = definition.Type switch
        {
            CustomFieldTypes.Text => TextRule(config, value),
            CustomFieldTypes.Number => NumberRule(config, value),
            CustomFieldTypes.Date => DateRule(config, value),
            CustomFieldTypes.Boolean => AsBoolean(value) is null ? "boolean" : null,
            CustomFieldTypes.Select => SelectRule(config, value),
            CustomFieldTypes.EntityReference => value is string ? null : "string",
            _ => null,
        };
        if (broken is not null)
        {
            return [new CustomFieldValueError(path, broken, IsRule: true, definition.Label)];
        }

        var custom = definition.Type switch
        {
            CustomFieldTypes.Text => Matches(config, (string)value) ? null : "pattern_mismatch",
            CustomFieldTypes.EntityReference => referenceExists(Setting(config, "target_entity") ?? string.Empty, (string)value) ? null : "invalid_reference",
            _ => null,
        };
        return custom is null ? [] : [new CustomFieldValueError(path, custom, IsRule: false)];
    }

    private static string? TextRule(JsonElement config, object value)
    {
        if (value is not string text)
        {
            return "string";
        }

        var tooShort = text.Length < (Number(config, "min_length") ?? 0d) ? "min" : null;
        return text.Length > (Number(config, "max_length") ?? DefaultMaxLength) ? "max" : tooShort;
    }

    private static string? NumberRule(JsonElement config, object value)
    {
        if (!CustomFieldScalars.TryNumber(value, out var number) || Math.Abs(number) >= LargestNumber)
        {
            return "numeric";
        }

        var precision = (int)(Number(config, "precision") ?? 0d);
        if (Math.Abs(Math.Round(number, precision, MidpointRounding.AwayFromZero) - number) > 0d)
        {
            return precision == 0 ? "integer" : "numeric";
        }

        var tooLarge = number > Number(config, "max") ? "max" : null;
        return number < Number(config, "min") ? "min" : tooLarge;
    }

    private static string? DateRule(JsonElement config, object value)
    {
        var withTime = config.TryGetProperty("include_time", out var raw) && raw.ValueKind == JsonValueKind.True;
        var valid = value is string text
            && (withTime
                ? DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out _)
                : DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _));
        return valid ? null : "regex";
    }

    private static string? SelectRule(JsonElement config, object value)
    {
        var broken = value is string text && Options(config).Contains(text) ? null : "in";
        return value is string ? broken : "string";
    }

    private static bool Matches(JsonElement config, string value)
    {
        if (Setting(config, "pattern") is not { Length: > 0 } pattern)
        {
            return true;
        }

        try
        {
            return Regex.IsMatch(value, pattern, RegexOptions.None, TimeSpan.FromSeconds(1));
        }
        catch (Exception exception) when (exception is ArgumentException or RegexMatchTimeoutException)
        {
            return false;
        }
    }

    private static HashSet<string> Options(JsonElement config)
    {
        var options = new HashSet<string>(StringComparer.Ordinal);
        if (config.TryGetProperty("options", out var list) && list.ValueKind == JsonValueKind.Array)
        {
            for (var index = 0; index < list.GetArrayLength(); index++)
            {
                if (list[index].ValueKind == JsonValueKind.Object && list[index].TryGetProperty("value", out var value))
                {
                    _ = options.Add(CustomFieldScalars.Text(CustomFieldScalars.FromJson(value)));
                }
            }
        }

        return options;
    }

    private static string? Setting(JsonElement config, string name) =>
        config.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static double? Number(JsonElement config, string name) =>
        config.TryGetProperty(name, out var value) && CustomFieldScalars.TryNumber(CustomFieldScalars.FromJson(value), out var number) ? number : null;
}
