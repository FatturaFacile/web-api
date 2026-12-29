// <copyright file="MemberCustomFieldRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Common.Exceptions;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Checks the custom values of a person against the fields the company configured.</summary>
/// <param name="fields">The configured fields.</param>
public sealed class MemberCustomFieldRules(IRepository<AssociationCustomField> fields)
{
    private static readonly string[] BooleanTexts = ["true", "false", "0", "1"];

    /// <summary>Validates the values and returns them as JSON.</summary>
    /// <param name="values">The values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The JSON, null without values.</returns>
    public Task<string?> ValidateAsync(IReadOnlyDictionary<string, JsonElement> values, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(values);
        return ValidateCoreAsync(values, cancellationToken);
    }

    private static bool IsEmpty(JsonElement value) =>
        value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined
        || (value.ValueKind == JsonValueKind.String && string.IsNullOrEmpty(value.GetString()));

    private static bool Matches(AssociationCustomField field, JsonElement value)
    {
        var text = value.ValueKind == JsonValueKind.String ? value.GetString() ?? string.Empty : value.GetRawText();
        return value.ValueKind is JsonValueKind.String or JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False
            && field.Type switch
            {
                "number" => decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out _),
                "boolean" => BooleanTexts.Contains(text, StringComparer.Ordinal),
                "date" => DateOnly.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out _),
                "select" => Options(field).Contains(text, StringComparer.Ordinal),
                _ => true,
            };
    }

    private static string[] Options(AssociationCustomField field) =>
        string.IsNullOrWhiteSpace(field.OptionsJson) ? [] : JsonSerializer.Deserialize<string[]>(field.OptionsJson) ?? [];

    private static string? Serialize(IReadOnlyDictionary<string, JsonElement> values) => values.Count == 0 ? null : JsonSerializer.Serialize(values);

    private async Task<string?> ValidateCoreAsync(IReadOnlyDictionary<string, JsonElement> values, CancellationToken cancellationToken)
    {
        var active = await fields.ListAsync(f => f.IsActive, cancellationToken).ConfigureAwait(false);
        var byCode = active.GroupBy(f => f.Code, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
        List<ValidationFailure> failures = [.. values.Keys.Where(k => !byCode.ContainsKey(k)).Select(k => new ValidationFailure($"custom_fields.{k}", "This field is not configured."))];
        foreach (var (code, field) in byCode)
        {
            if (!values.TryGetValue(code, out var value) || IsEmpty(value))
            {
                if (field.IsRequired)
                {
                    failures.Add(new ValidationFailure($"custom_fields.{code}", "This field is required."));
                }
            }
            else if (!Matches(field, value))
            {
                failures.Add(new ValidationFailure($"custom_fields.{code}", "The value is not valid."));
            }
        }

        return failures.Count > 0 ? throw new ValidationException(failures) : Serialize(values);
    }
}
