// <copyright file="PolicyRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.ObjectModel;
using System.Text.Json;
using FatturaFacile.Domain.AiGovernance;

namespace FatturaFacile.Application.AiGovernance.Policy;

/// <summary>
/// The rules of the detectors of personal data of a policy (Laravel "AiPolicyService::normaliseRules"): every kind has an entry
/// and unknown kinds are dropped.
/// </summary>
public static class PolicyRules
{
    private static JsonSerializerOptions JsonOptions { get; } = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    /// <summary>Gets the rules of a company that never changed them: every detector on, no custom pattern.</summary>
    /// <returns>The JSON object of the rules.</returns>
    public static string DefaultJson() => Normalise(rules: null);

    /// <summary>Builds the stored rules from the rules a request sent.</summary>
    /// <param name="rules">The rules by kind of personal data; a kind that is missing gets the default.</param>
    /// <returns>The JSON object of the rules, with an entry for every kind.</returns>
    public static string Normalise(IReadOnlyDictionary<string, JsonElement>? rules)
    {
        var normalised = new Dictionary<string, PiiEntityRuleDto>(StringComparer.Ordinal);
        foreach (var type in PiiEntityTypes.All)
        {
            var enabled = true;
            IReadOnlyList<string> patterns = [];
            if (rules is not null && rules.TryGetValue(type, out var rule) && rule.ValueKind == JsonValueKind.Object)
            {
                enabled = !rule.TryGetProperty("enabled", out var flag) || Truthy(flag);
                if (rule.TryGetProperty("patterns", out var list) && list.ValueKind == JsonValueKind.Array)
                {
                    patterns = StringItems(list);
                }
            }

            normalised[type] = new PiiEntityRuleDto(enabled, patterns);
        }

        return JsonSerializer.Serialize(normalised, JsonOptions);
    }

    /// <summary>Reads the stored rules.</summary>
    /// <param name="json">The stored JSON object.</param>
    /// <returns>The rule of every kind of personal data; the defaults when nothing is stored.</returns>
    public static IReadOnlyDictionary<string, PiiEntityRuleDto> Parse(string? json)
    {
        var stored = string.IsNullOrWhiteSpace(json)
            ? null
            : JsonSerializer.Deserialize<Dictionary<string, PiiEntityRuleDto>>(json, JsonOptions);
        return stored is null ? Parse(DefaultJson()) : new ReadOnlyDictionary<string, PiiEntityRuleDto>(stored);
    }

    private static bool Truthy(JsonElement flag) => flag.ValueKind == JsonValueKind.Number ? NonZero(flag) : IsTrueValue(flag);

    private static bool NonZero(JsonElement number) => number.TryGetInt64(out var value) && value != 0;

    private static bool IsTrueValue(JsonElement flag) => flag.ValueKind == JsonValueKind.True || IsTrueText(flag.ValueKind == JsonValueKind.String ? flag.GetString() : null);

    private static bool IsTrueText(string? text) => string.Equals(text, "1", StringComparison.Ordinal) || string.Equals(text, "true", StringComparison.OrdinalIgnoreCase);

    private static List<string> StringItems(JsonElement list)
    {
        var items = new List<string>();
        for (var index = 0; index < list.GetArrayLength(); index++)
        {
            if (list[index].ValueKind == JsonValueKind.String)
            {
                items.Add(list[index].GetString()!);
            }
        }

        return items;
    }
}
