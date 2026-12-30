// <copyright file="JsonFieldReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Behaviors;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.Operations;

/// <summary>
/// Reads the fields of a JSON request body into <see cref="Optional{T}"/> values: an absent field stays absent, an
/// explicit null (or blank string) is a present null, and a value of the wrong JSON type is collected as a field error
/// instead of failing at the first one, like a Laravel form request. Every reader accepts an optional error key so the
/// fields of nested items are reported as "items.0.price".
/// </summary>
public sealed class JsonFieldReader
{
    private const string DateOnlyFormat = "yyyy-MM-dd";

    private readonly Dictionary<string, IReadOnlyList<string>> _errors = [with(StringComparer.Ordinal)];

    /// <summary>
    /// Gets the JSON type errors collected so far, keyed by field.
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> TypeErrors => _errors;

    /// <summary>
    /// Fails with every field error at once: the JSON type errors plus the rule violations of the other fields.
    /// Without type errors the validation pipeline behavior validates the command.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="command">The command built from the payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <returns>The command.</returns>
    /// <exception cref="RequestValidationException">The payload has type errors.</exception>
    public T EnsureTypes<T>(T command, IValidator<T> validator)
    {
        ArgumentNullException.ThrowIfNull(validator);
        if (_errors.Count == 0)
        {
            return command;
        }

        var errors = new Dictionary<string, IReadOnlyList<string>>(_errors, StringComparer.Ordinal);
        foreach (var group in validator.Validate(command).Errors.GroupBy(e => FieldNames.ToSnakeCase(e.PropertyName), StringComparer.Ordinal))
        {
            _ = errors.TryAdd(group.Key, [.. group.Select(e => e.ErrorMessage)]);
        }

        throw new RequestValidationException(errors);
    }

    /// <summary>
    /// Same as <see cref="EnsureTypes{T}"/> for validators with asynchronous rules.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="command">The command built from the payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    /// <exception cref="RequestValidationException">The payload has type errors.</exception>
    public Task<T> EnsureTypesAsync<T>(T command, IValidator<T> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(validator);
        return _errors.Count == 0 ? Task.FromResult(command) : FailAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads a JSON object field as a map of its properties (the values are detached copies).
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="name">The field name.</param>
    /// <returns>The optional value.</returns>
    public Optional<IReadOnlyDictionary<string, JsonElement>?> ReadObject(JsonElement body, string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (!TryGet(body, name, out var value))
        {
            return default;
        }

        if (value.ValueKind == JsonValueKind.Null)
        {
            return new Optional<IReadOnlyDictionary<string, JsonElement>?>(value: null);
        }

        if (value.ValueKind == JsonValueKind.Object)
        {
            var map = value.Deserialize<Dictionary<string, JsonElement>>() ?? [with(StringComparer.Ordinal)];
            return new Optional<IReadOnlyDictionary<string, JsonElement>?>(map);
        }

        AddError(name, $"The {Label(name)} field must be an array.");
        return default;
    }

    /// <summary>
    /// Reads a structured JSON field (a JSON object or array, like a PHP array) as a detached copy.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="name">The field name.</param>
    /// <param name="errorKey">The key the error is reported under, when not the field name.</param>
    /// <returns>The optional value.</returns>
    public Optional<JsonElement?> ReadStructure(JsonElement body, string name, string? errorKey = null)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (!TryGet(body, name, out var value))
        {
            return default;
        }

        if (value.ValueKind == JsonValueKind.Null)
        {
            return new Optional<JsonElement?>(value: null);
        }

        if (value.ValueKind is JsonValueKind.Object or JsonValueKind.Array)
        {
            return new Optional<JsonElement?>(value.Clone());
        }

        AddError(errorKey ?? name, $"The {Label(errorKey ?? name)} field must be an array.");
        return default;
    }

    /// <summary>
    /// Reads a JSON array field as its elements (detached copies); a JSON object is not an array.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="name">The field name.</param>
    /// <param name="errorKey">The key the error is reported under, when not the field name.</param>
    /// <returns>The optional elements.</returns>
    public Optional<IReadOnlyList<JsonElement>?> ReadArray(JsonElement body, string name, string? errorKey = null)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (!TryGet(body, name, out var value))
        {
            return default;
        }

        if (value.ValueKind == JsonValueKind.Null)
        {
            return new Optional<IReadOnlyList<JsonElement>?>(value: null);
        }

        if (value.ValueKind == JsonValueKind.Array)
        {
            var items = new List<JsonElement>();
            for (var index = 0; index < value.GetArrayLength(); index++)
            {
                items.Add(value[index].Clone());
            }

            return new Optional<IReadOnlyList<JsonElement>?>(items);
        }

        AddError(errorKey ?? name, $"The {Label(errorKey ?? name)} field must be an array.");
        return default;
    }

    /// <summary>
    /// Reads a JSON array of strings; an item of another type is reported as "name.index".
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="name">The field name.</param>
    /// <returns>The optional strings (trimmed).</returns>
    public Optional<IReadOnlyList<string>?> ReadStringList(JsonElement body, string name)
    {
        var array = ReadArray(body, name);
        if (!array.HasValue)
        {
            return default;
        }

        if (array.Value is null)
        {
            return new Optional<IReadOnlyList<string>?>(value: null);
        }

        var items = new List<string>(array.Value.Count);
        for (var index = 0; index < array.Value.Count; index++)
        {
            var item = array.Value[index];
            if (item.ValueKind == JsonValueKind.String)
            {
                items.Add(item.GetString()!.Trim());
            }
            else
            {
                var key = $"{name}.{index.ToString(CultureInfo.InvariantCulture)}";
                AddError(key, $"The {Label(key)} field must be a string.");
            }
        }

        return new Optional<IReadOnlyList<string>?>(items);
    }

    /// <summary>
    /// Reads a JSON array of UUIDs in which an item may be null; an item that is not a UUID is reported as "name.index".
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="name">The field name.</param>
    /// <returns>The optional identifiers (null items stay null).</returns>
    public Optional<IReadOnlyList<Guid?>?> ReadNullableGuidList(JsonElement body, string name)
    {
        var array = ReadArray(body, name);
        if (!array.HasValue)
        {
            return default;
        }

        if (array.Value is null)
        {
            return new Optional<IReadOnlyList<Guid?>?>(value: null);
        }

        var items = new List<Guid?>(array.Value.Count);
        for (var index = 0; index < array.Value.Count; index++)
        {
            var item = array.Value[index];
            if (item.ValueKind == JsonValueKind.Null)
            {
                items.Add(null);
            }
            else if (item.ValueKind == JsonValueKind.String && Guid.TryParseExact(item.GetString()!.Trim(), "D", out var id))
            {
                items.Add(id);
            }
            else
            {
                var key = $"{name}.{index.ToString(CultureInfo.InvariantCulture)}";
                AddError(key, $"The {Label(key)} field must be a valid UUID.");
            }
        }

        return new Optional<IReadOnlyList<Guid?>?>(items);
    }

    /// <summary>
    /// Reads a JSON array of UUIDs; an item that is not a UUID is reported instead of stopping the reading of the other fields.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="name">The field name.</param>
    /// <returns>The optional identifiers.</returns>
    public Optional<IReadOnlyList<Guid>?> ReadGuidList(JsonElement body, string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        var sent = ReadNullableGuidList(body, name);
        if (!sent.HasValue)
        {
            return default;
        }

        if (sent.Value is null)
        {
            return new Optional<IReadOnlyList<Guid>?>(value: null);
        }

        if (sent.Value.Contains(null))
        {
            AddError(name, $"The {Label(name)} field must only contain valid UUIDs.");
        }

        return new Optional<IReadOnlyList<Guid>?>([.. sent.Value.OfType<Guid>()]);
    }

    /// <summary>
    /// Reads a JSON array of numbers (numbers or numeric strings); an item of another type is reported as "name.index".
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="name">The field name.</param>
    /// <param name="errorKey">The key the errors are reported under, when not the field name.</param>
    /// <returns>The optional numbers.</returns>
    public Optional<IReadOnlyList<decimal>?> ReadDecimalList(JsonElement body, string name, string? errorKey = null)
    {
        var array = ReadArray(body, name, errorKey);
        if (!array.HasValue)
        {
            return default;
        }

        if (array.Value is null)
        {
            return new Optional<IReadOnlyList<decimal>?>(value: null);
        }

        var items = new List<decimal>(array.Value.Count);
        for (var index = 0; index < array.Value.Count; index++)
        {
            var item = array.Value[index];
            var text = item.ValueKind is JsonValueKind.Number or JsonValueKind.String ? item.ToString().Trim() : null;
            if (text is not null && decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed))
            {
                items.Add(parsed);
            }
            else
            {
                var key = $"{errorKey ?? name}.{index.ToString(CultureInfo.InvariantCulture)}";
                AddError(key, $"The {Label(key)} field must be a number.");
            }
        }

        return new Optional<IReadOnlyList<decimal>?>(items);
    }

    /// <summary>
    /// Reads a JSON object whose values are numbers (numbers or numeric strings), like a PHP map of quantities; a JSON
    /// array reads as a map keyed by position ("0", "1"), as PHP arrays do. A value of another type is reported as
    /// "name.key".
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="name">The field name.</param>
    /// <returns>The optional map, in the order of the properties.</returns>
    public Optional<IReadOnlyDictionary<string, decimal>?> ReadDecimalMap(JsonElement body, string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (!TryGet(body, name, out var value))
        {
            return default;
        }

        if (value.ValueKind == JsonValueKind.Null)
        {
            return new Optional<IReadOnlyDictionary<string, decimal>?>(value: null);
        }

        if (value.ValueKind is not (JsonValueKind.Object or JsonValueKind.Array))
        {
            AddError(name, $"The {Label(name)} field must be an array.");
            return default;
        }

        var entries = new List<(string Key, JsonElement Item)>();
        if (value.ValueKind == JsonValueKind.Object)
        {
            entries.AddRange(value.Deserialize<Dictionary<string, JsonElement>>()!.Select(pair => (pair.Key, pair.Value)));
        }
        else
        {
            for (var index = 0; index < value.GetArrayLength(); index++)
            {
                entries.Add((index.ToString(CultureInfo.InvariantCulture), value[index]));
            }
        }

        var result = new Dictionary<string, decimal>(StringComparer.Ordinal);
        foreach (var (key, item) in entries)
        {
            var text = item.ValueKind is JsonValueKind.Number or JsonValueKind.String ? item.ToString().Trim() : null;
            if (text is not null && decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed))
            {
                result[key] = parsed;
            }
            else
            {
                var errorKey = $"{name}.{key}";
                AddError(errorKey, $"The {Label(errorKey)} field must be a number.");
            }
        }

        return new Optional<IReadOnlyDictionary<string, decimal>?>(result);
    }

    /// <summary>
    /// Reads a JSON object whose values are strings or null (a locale map); a value of another type is reported as
    /// "name.key".
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="name">The field name.</param>
    /// <returns>The optional map (values are not trimmed).</returns>
    public Optional<IReadOnlyDictionary<string, string?>?> ReadStringMap(JsonElement body, string name)
    {
        var map = ReadObject(body, name);
        if (!map.HasValue)
        {
            return default;
        }

        if (map.Value is null)
        {
            return new Optional<IReadOnlyDictionary<string, string?>?>(value: null);
        }

        var result = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (var (key, value) in map.Value)
        {
            if (value.ValueKind is JsonValueKind.String or JsonValueKind.Null)
            {
                result[key] = value.GetString();
            }
            else
            {
                var errorKey = $"{name}.{key}";
                AddError(errorKey, $"The {Label(errorKey)} field must be a string.");
            }
        }

        return new Optional<IReadOnlyDictionary<string, string?>?>(result);
    }

    /// <summary>
    /// Reads a JSON object whose values are booleans (true, false, 1, 0 or their string forms), like the choices of a customer by
    /// line; a value of another type is reported as "name.key".
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="name">The field name.</param>
    /// <returns>The optional map.</returns>
    public Optional<IReadOnlyDictionary<string, bool>?> ReadBooleanMap(JsonElement body, string name)
    {
        var map = ReadObject(body, name);
        if (!map.HasValue)
        {
            return default;
        }

        if (map.Value is null)
        {
            return new Optional<IReadOnlyDictionary<string, bool>?>(value: null);
        }

        var result = new Dictionary<string, bool>(StringComparer.Ordinal);
        foreach (var (key, value) in map.Value)
        {
            var text = value.ValueKind is JsonValueKind.String or JsonValueKind.Number ? value.ToString().Trim() : null;
            if (value.ValueKind == JsonValueKind.True || string.Equals(text, "1", StringComparison.Ordinal))
            {
                result[key] = true;
            }
            else if (value.ValueKind == JsonValueKind.False || string.Equals(text, "0", StringComparison.Ordinal))
            {
                result[key] = false;
            }
            else
            {
                var errorKey = $"{name}.{key}";
                AddError(errorKey, $"The {Label(errorKey)} field must be true or false.");
            }
        }

        return new Optional<IReadOnlyDictionary<string, bool>?>(result);
    }

    /// <summary>
    /// Reads a trimmed string field.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="name">The field name.</param>
    /// <param name="errorKey">The key the error is reported under, when not the field name.</param>
    /// <returns>The optional value.</returns>
    public Optional<string?> ReadString(JsonElement body, string name, string? errorKey = null)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (!TryGet(body, name, out var value))
        {
            return default;
        }

        if (IsEmpty(value))
        {
            return new Optional<string?>(value: null);
        }

        if (value.ValueKind == JsonValueKind.String)
        {
            return new Optional<string?>(value.GetString()!.Trim());
        }

        AddError(errorKey ?? name, $"The {Label(errorKey ?? name)} field must be a string.");
        return default;
    }

    /// <summary>
    /// Reads a UUID field.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="name">The field name.</param>
    /// <param name="errorKey">The key the error is reported under, when not the field name.</param>
    /// <returns>The optional value.</returns>
    public Optional<Guid?> ReadGuid(JsonElement body, string name, string? errorKey = null)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (!TryGet(body, name, out var value))
        {
            return default;
        }

        if (IsEmpty(value))
        {
            return new Optional<Guid?>(value: null);
        }

        if (value.ValueKind == JsonValueKind.String && Guid.TryParseExact(value.GetString()!.Trim(), "D", out var id))
        {
            return new Optional<Guid?>(id);
        }

        AddError(errorKey ?? name, $"The {Label(errorKey ?? name)} field must be a valid UUID.");
        return default;
    }

    /// <summary>
    /// Reads a date field as a UTC instant.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="name">The field name.</param>
    /// <param name="errorKey">The key the error is reported under, when not the field name.</param>
    /// <returns>The optional value.</returns>
    public Optional<DateTime?> ReadDate(JsonElement body, string name, string? errorKey = null)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (!TryGet(body, name, out var value))
        {
            return default;
        }

        if (IsEmpty(value))
        {
            return new Optional<DateTime?>(value: null);
        }

        if (value.ValueKind == JsonValueKind.String
            && DateTimeOffset.TryParse(value.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsed))
        {
            return new Optional<DateTime?>(parsed.UtcDateTime);
        }

        AddError(errorKey ?? name, $"The {Label(errorKey ?? name)} field must be a valid date.");
        return default;
    }

    /// <summary>
    /// Reads a calendar date written exactly as "yyyy-MM-dd" (Laravel "date_format:Y-m-d").
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="name">The field name.</param>
    /// <param name="errorKey">The key the error is reported under, when not the field name.</param>
    /// <returns>The optional value.</returns>
    public Optional<DateOnly?> ReadDateOnly(JsonElement body, string name, string? errorKey = null)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (!TryGet(body, name, out var value))
        {
            return default;
        }

        if (IsEmpty(value))
        {
            return new Optional<DateOnly?>(value: null);
        }

        if (value.ValueKind == JsonValueKind.String
            && DateOnly.TryParseExact(value.GetString(), DateOnlyFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
        {
            return new Optional<DateOnly?>(parsed);
        }

        AddError(errorKey ?? name, $"The {Label(errorKey ?? name)} field must match the format Y-m-d.");
        return default;
    }

    /// <summary>
    /// Reads a number written as a JSON number or a numeric string (Laravel "numeric").
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="name">The field name.</param>
    /// <param name="errorKey">The key the error is reported under, when not the field name.</param>
    /// <returns>The optional value.</returns>
    public Optional<decimal?> ReadDecimal(JsonElement body, string name, string? errorKey = null)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (!TryGet(body, name, out var value))
        {
            return default;
        }

        if (IsEmpty(value))
        {
            return new Optional<decimal?>(value: null);
        }

        var text = value.ValueKind is JsonValueKind.Number or JsonValueKind.String ? value.ToString().Trim() : null;
        if (text is not null && decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed))
        {
            return new Optional<decimal?>(parsed);
        }

        AddError(errorKey ?? name, $"The {Label(errorKey ?? name)} field must be a number.");
        return default;
    }

    /// <summary>
    /// Reads a whole number written as a JSON number or a string of digits (Laravel "integer").
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="name">The field name.</param>
    /// <param name="errorKey">The key the error is reported under, when not the field name.</param>
    /// <returns>The optional value.</returns>
    public Optional<int?> ReadInt(JsonElement body, string name, string? errorKey = null)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (!TryGet(body, name, out var value))
        {
            return default;
        }

        if (IsEmpty(value))
        {
            return new Optional<int?>(value: null);
        }

        var text = value.ValueKind is JsonValueKind.Number or JsonValueKind.String ? value.ToString().Trim() : null;
        if (text is not null && int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var parsed))
        {
            return new Optional<int?>(parsed);
        }

        AddError(errorKey ?? name, $"The {Label(errorKey ?? name)} field must be an integer.");
        return default;
    }

    /// <summary>
    /// Reads a boolean field (true, false, 1, 0, "1", "0").
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="name">The field name.</param>
    /// <param name="errorKey">The key the error is reported under, when not the field name.</param>
    /// <returns>The optional value.</returns>
    public Optional<bool?> ReadBoolean(JsonElement body, string name, string? errorKey = null)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (!TryGet(body, name, out var value))
        {
            return default;
        }

        if (IsEmpty(value))
        {
            return new Optional<bool?>(value: null);
        }

        var text = value.ValueKind is JsonValueKind.String or JsonValueKind.Number ? value.ToString().Trim() : null;
        if (value.ValueKind == JsonValueKind.True || string.Equals(text, "1", StringComparison.Ordinal))
        {
            return new Optional<bool?>(value: true);
        }

        if (value.ValueKind == JsonValueKind.False || string.Equals(text, "0", StringComparison.Ordinal))
        {
            return new Optional<bool?>(value: false);
        }

        AddError(errorKey ?? name, $"The {Label(errorKey ?? name)} field must be true or false.");
        return default;
    }

    private static bool TryGet(JsonElement body, string name, out JsonElement value)
    {
        value = default;
        return body.ValueKind == JsonValueKind.Object && body.TryGetProperty(name, out value);
    }

    private static bool IsEmpty(JsonElement value) =>
        value.ValueKind == JsonValueKind.Null || (value.ValueKind == JsonValueKind.String && string.IsNullOrWhiteSpace(value.GetString()));

    private static string Label(string name) => name.Replace('_', ' ');

    private void AddError(string name, string message) => _errors[name] = [message];

    private async Task<T> FailAsync<T>(T command, IValidator<T> validator, CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, IReadOnlyList<string>>(_errors, StringComparer.Ordinal);
        var result = await validator.ValidateAsync(command, cancellationToken).ConfigureAwait(false);
        // The rules name their fields as the pipeline does: "NetAmount" is the "net_amount" of the body
        foreach (var group in result.Errors.GroupBy(e => FieldNames.ToSnakeCase(e.PropertyName), StringComparer.Ordinal))
        {
            _ = errors.TryAdd(group.Key, [.. group.Select(e => e.ErrorMessage)]);
        }

        throw new RequestValidationException(errors);
    }
}
