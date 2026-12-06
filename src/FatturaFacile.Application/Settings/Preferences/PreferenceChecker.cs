// <copyright file="PreferenceChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace FatturaFacile.Application.Settings.Preferences;

/// <summary>
/// Checks a preference body against the rules of its group and keeps only the options the group defines. Blank texts
/// count as null and texts are trimmed (Laravel "ConvertEmptyStringsToNull" and "TrimStrings"). Every error of the
/// body is collected, keyed by the dotted path of the option.
/// </summary>
public static class PreferenceChecker
{
    private const decimal Zero = 0m;

    /// <summary>
    /// Checks a body.
    /// </summary>
    /// <param name="group">The preference group; an unknown group has no rules and keeps nothing.</param>
    /// <param name="body">The JSON body; anything but an object is read as an empty one.</param>
    /// <returns>The validated options and the errors.</returns>
    public static PreferenceCheck Check(string? group, JsonElement body)
    {
        Dictionary<string, List<string>> errors = [with(StringComparer.Ordinal)];
        Dictionary<string, JsonElement> values = [with(StringComparer.Ordinal)];
        var rule = PreferenceSchemas.ForGroup(group);
        if (rule is null || body.ValueKind != JsonValueKind.Object)
        {
            return new PreferenceCheck(values, new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal));
        }

        var node = ReadObject(rule, body, string.Empty, errors);
        foreach (var (key, child) in node)
        {
            values[key] = JsonElement.Parse(child?.ToJsonString() ?? "null");
        }

        return new PreferenceCheck(values, errors.ToDictionary(pair => pair.Key, pair => (IReadOnlyList<string>)pair.Value, StringComparer.Ordinal));
    }

    private static string Label(string path) => path.Replace('_', ' ');

    private static string Join(string parent, string name) => parent.Length == 0 ? name : parent + "." + name;

    private static void Fail(Dictionary<string, List<string>> errors, string path, string message)
    {
        if (!errors.TryGetValue(path, out var list))
        {
            list = [];
            errors[path] = list;
        }

        list.Add(message);
    }

    private static bool IsBlank(JsonElement value) =>
        value.ValueKind == JsonValueKind.Null || (value.ValueKind == JsonValueKind.String && string.IsNullOrWhiteSpace(value.GetString()));

    private static JsonObject ReadObject(PreferenceRule rule, JsonElement body, string path, Dictionary<string, List<string>> errors)
    {
        var result = new JsonObject();
        foreach (var (name, child) in rule.Children!)
        {
            var childPath = Join(path, name);
            if (!body.TryGetProperty(name, out var value))
            {
                if (child.Required)
                {
                    Fail(errors, childPath, $"The {Label(childPath)} field is required.");
                }

                continue;
            }

            if (Validate(child, value, childPath, errors, out var node))
            {
                result[name] = node;
            }
        }

        return result;
    }

    private static bool Validate(PreferenceRule rule, JsonElement value, string path, Dictionary<string, List<string>> errors, out JsonNode? node)
    {
        node = null;
        if (IsBlank(value))
        {
            if (rule.Required)
            {
                Fail(errors, path, $"The {Label(path)} field is required.");
                return false;
            }

            return true;
        }

        return rule.Kind switch
        {
            PreferenceKind.Text => ValidateText(rule, value, path, errors, out node),
            PreferenceKind.WholeNumber or PreferenceKind.Number => ValidateNumber(rule, value, path, errors, out node),
            PreferenceKind.Boolean => ValidateBoolean(value, path, errors, out node),
            PreferenceKind.Section => ValidateObject(rule, value, path, errors, out node),
            PreferenceKind.List => ValidateList(rule, value, path, errors, out node),
            PreferenceKind.Map => ValidateMap(rule, value, path, errors, out node),
            _ => throw new ArgumentOutOfRangeException(nameof(rule), rule.Kind, "The preference kind is not supported."),
        };
    }

    private static bool ValidateText(PreferenceRule rule, JsonElement value, string path, Dictionary<string, List<string>> errors, out JsonNode? node)
    {
        node = null;
        if (value.ValueKind != JsonValueKind.String)
        {
            Fail(errors, path, $"The {Label(path)} field must be a string.");
            return false;
        }

        var text = value.GetString()!.Trim();
        var message = TextError(rule, text, path);
        if (message is not null)
        {
            Fail(errors, path, message);
            return false;
        }

        node = JsonValue.Create(text);
        return true;
    }

    private static string? TextError(PreferenceRule rule, string text, string path) =>
        LengthError(rule, text, path)
        ?? AllowedError(rule, text, path)
        ?? (FormatIsValid(rule, text) ? null : FormatMessage(rule, path));

    private static string? LengthError(PreferenceRule rule, string text, string path) =>
        rule.MaxLength is { } max && text.Length > max
            ? $"The {Label(path)} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters."
            : null;

    private static string? AllowedError(PreferenceRule rule, string text, string path) =>
        rule.Allowed is { } allowed && !allowed.Contains(text, StringComparer.Ordinal)
            ? $"The selected {Label(path)} is invalid."
            : null;

    private static string FormatMessage(PreferenceRule rule, string path) =>
        rule.IsEmail ? $"The {Label(path)} field must be a valid email address." : $"The {Label(path)} field format is invalid.";

    private static bool FormatIsValid(PreferenceRule rule, string text) =>
        PatternIsValid(rule, text) && KindIsValid(rule, text);

    private static bool PatternIsValid(PreferenceRule rule, string text) =>
        (rule.Pattern?.IsMatch(text) ?? true) && (!rule.IsEmail || IsEmail(text));

    private static bool KindIsValid(PreferenceRule rule, string text) =>
        (!rule.IsTimezone || TimeZoneInfo.TryFindSystemTimeZoneById(text, out _)) && (!rule.IsUuid || Guid.TryParseExact(text, "D", out _));

    private static bool IsEmail(string text)
    {
        var at = text.IndexOf('@', StringComparison.Ordinal);
        return at > 0 && at == text.LastIndexOf('@', StringComparison.Ordinal) && at < text.Length - 1 && !text.Any(char.IsWhiteSpace);
    }

    private static bool ValidateNumber(PreferenceRule rule, JsonElement value, string path, Dictionary<string, List<string>> errors, out JsonNode? node)
    {
        node = null;
        var number = Parse(value);
        var integer = rule.Kind == PreferenceKind.WholeNumber;
        if (number is null || (integer && number != decimal.Truncate(number.Value)))
        {
            Fail(errors, path, integer ? $"The {Label(path)} field must be an integer." : $"The {Label(path)} field must be a number.");
            return false;
        }

        if (rule.Minimum is { } min && rule.Maximum is { } max && (number < min || number > max))
        {
            Fail(errors, path, $"The {Label(path)} field must be between {min.ToString(CultureInfo.InvariantCulture)} and {max.ToString(CultureInfo.InvariantCulture)}.");
            return false;
        }

        node = JsonNode.Parse(value.GetRawText());
        return true;
    }

    private static decimal? Parse(JsonElement value)
    {
        var parsed = Zero;
        var ok = value.ValueKind == JsonValueKind.Number
            ? value.TryGetDecimal(out parsed)
            : value.ValueKind == JsonValueKind.String && decimal.TryParse(value.GetString(), NumberStyles.Number, CultureInfo.InvariantCulture, out parsed);
        return ok ? parsed : null;
    }

    private static bool ValidateBoolean(JsonElement value, string path, Dictionary<string, List<string>> errors, out JsonNode? node)
    {
        node = null;
        var text = value.ValueKind is JsonValueKind.String or JsonValueKind.Number ? value.ToString().Trim() : null;
        var valid = value.ValueKind is JsonValueKind.True or JsonValueKind.False
            || string.Equals(text, "1", StringComparison.Ordinal)
            || string.Equals(text, "0", StringComparison.Ordinal);
        if (!valid)
        {
            Fail(errors, path, $"The {Label(path)} field must be true or false.");
            return false;
        }

        node = JsonNode.Parse(value.GetRawText());
        return true;
    }

    private static bool ValidateObject(PreferenceRule rule, JsonElement value, string path, Dictionary<string, List<string>> errors, out JsonNode? node)
    {
        node = null;
        if (value.ValueKind != JsonValueKind.Object)
        {
            Fail(errors, path, $"The {Label(path)} field must be an array.");
            return false;
        }

        node = ReadObject(rule, value, path, errors);
        return true;
    }

    private static bool ValidateList(PreferenceRule rule, JsonElement value, string path, Dictionary<string, List<string>> errors, out JsonNode? node)
    {
        node = null;
        if (value.ValueKind != JsonValueKind.Array)
        {
            Fail(errors, path, $"The {Label(path)} field must be an array.");
            return false;
        }

        if (rule.MaxLength is { } max && value.GetArrayLength() > max)
        {
            Fail(errors, path, $"The {Label(path)} field must not have more than {max.ToString(CultureInfo.InvariantCulture)} items.");
            return false;
        }

        var items = new JsonArray();
        var index = 0;
        var itemsValid = true;
        foreach (var item in JsonNode.Parse(value.GetRawText())!.AsArray())
        {
            var element = JsonElement.Parse(item?.ToJsonString() ?? "null");
            var itemPath = Join(path, index.ToString(CultureInfo.InvariantCulture));
            if (Validate(rule.Item!, element, itemPath, errors, out var itemNode))
            {
                items.Add(itemNode);
            }
            else
            {
                itemsValid = false;
            }

            index++;
        }

        node = items;
        return itemsValid;
    }

    private static bool ValidateMap(PreferenceRule rule, JsonElement value, string path, Dictionary<string, List<string>> errors, out JsonNode? node)
    {
        node = null;
        if (value.ValueKind != JsonValueKind.Object)
        {
            Fail(errors, path, $"The {Label(path)} field must be an array.");
            return false;
        }

        var map = new JsonObject();
        var mapValid = true;
        foreach (var (key, entry) in JsonNode.Parse(value.GetRawText())!.AsObject())
        {
            var keyMessage = rule.KeyError?.Invoke(key);
            if (keyMessage is not null)
            {
                Fail(errors, path, keyMessage);
                mapValid = false;
                continue;
            }

            var element = JsonElement.Parse(entry?.ToJsonString() ?? "null");
            if (Validate(rule.Item!, element, Join(path, key), errors, out var entryNode))
            {
                map[key] = entryNode;
            }
            else
            {
                mapValid = false;
            }
        }

        node = map;
        return mapValid;
    }
}
