// <copyright file="DefinitionConfigValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using FatturaFacile.Application.CustomFields.Formula;
using FatturaFacile.Domain.CustomFields;

namespace FatturaFacile.Application.CustomFields;

/// <summary>
/// The type specific checks of a definition: select options, number bounds, a text pattern that compiles, formulas
/// that parse and only read existing fields without loops, reference targets and the fields read by the rules.
/// </summary>
public static class DefinitionConfigValidator
{
    private const string CustomPrefix = "custom.";
    private const int MaxOptionLength = 100;
    private const int MaxPatternLength = 200;
    private const int MaxPrecision = 6;

    /// <summary>Checks a definition.</summary>
    /// <param name="definition">The entity, type and key with the config and rules about to be saved.</param>
    /// <param name="visibilityRule">The visibility rule given by the request.</param>
    /// <param name="requiredRule">The required rule given by the request.</param>
    /// <param name="existing">Every definition of the entity, the archived ones included.</param>
    /// <returns>The problems.</returns>
    public static IReadOnlyList<CustomFieldProblem> Validate(
        CustomFieldDefinition definition,
        JsonElement? visibilityRule,
        JsonElement? requiredRule,
        IReadOnlyList<CustomFieldDefinition> existing)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(existing);
        var problems = new List<CustomFieldProblem>();
        var config = CustomFieldJson.ParseObject(definition.ConfigJson);
        var problem = definition.Type switch
        {
            CustomFieldTypes.Select or CustomFieldTypes.Multiselect => Options(config),
            CustomFieldTypes.Number => Number(config),
            CustomFieldTypes.Text => Pattern(config),
            CustomFieldTypes.Formula => FormulaProblem(definition, config, existing),
            CustomFieldTypes.EntityReference => ReferenceTarget(config),
            _ => null,
        };
        if (problem is not null)
        {
            problems.Add(problem);
        }

        HashSet<string> known = [with(StringComparer.Ordinal), .. existing.Select(d => d.Key), definition.Key];
        foreach (var (name, rule) in new (string Name, JsonElement? Rule)[] { ("visibility_rule", visibilityRule), ("required_rule", requiredRule) })
        {
            if (rule is { } value && !RuleIsValid(value, definition.EntityType, known))
            {
                problems.Add(new CustomFieldProblem(name, "invalid_rule"));
            }
        }

        return problems;
    }

    private static bool RuleIsValid(JsonElement rule, string entity, HashSet<string> known)
    {
        var fields = new List<string>();
        var valid = ConditionRuleInspector.Inspect(rule, fields);
        return valid && fields.TrueForAll(f => f.StartsWith(CustomPrefix, StringComparison.Ordinal)
            ? known.Contains(f[CustomPrefix.Length..])
            : CustomFieldEntities.StandardFields(entity).Contains(f, StringComparer.Ordinal));
    }

    private static CustomFieldProblem? Options(JsonElement config)
    {
        if (!config.TryGetProperty("options", out var options) || options.ValueKind != JsonValueKind.Array || options.GetArrayLength() == 0)
        {
            return new CustomFieldProblem("config.options", "options_required");
        }

        var seen = new HashSet<string>(StringComparer.Ordinal);
        using var items = options.EnumerateArray();
        foreach (var option in items)
        {
            var value = option.ValueKind == JsonValueKind.Object && option.TryGetProperty("value", out var raw) ? Scalar(raw) : null;
            if (string.IsNullOrWhiteSpace(value) || value.Length > MaxOptionLength || !seen.Add(value))
            {
                return new CustomFieldProblem("config.options", "options_invalid");
            }
        }

        return null;
    }

    private static string? Scalar(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.String => value.GetString(),
        JsonValueKind.Number => value.GetRawText(),
        JsonValueKind.True => "1",
        JsonValueKind.Undefined or JsonValueKind.Object or JsonValueKind.Array => null,
        JsonValueKind.False or JsonValueKind.Null => null,
        _ => null,
    };

    private static CustomFieldProblem? Number(JsonElement config)
    {
        var given = config.TryGetProperty("precision", out var raw) && raw.ValueKind != JsonValueKind.Null;
        var precision = given ? Numeric(raw) : 0d;
        if (precision is null or < 0 or > MaxPrecision)
        {
            return new CustomFieldProblem("config.precision", "precision_invalid");
        }

        var min = config.TryGetProperty("min", out var low) ? Numeric(low) : null;
        var max = config.TryGetProperty("max", out var high) ? Numeric(high) : null;
        return min > max ? new CustomFieldProblem("config.max", "range_invalid") : null;
    }

    private static double? Numeric(JsonElement value) =>
        value.ValueKind is JsonValueKind.Number or JsonValueKind.String
        && double.TryParse(value.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var number)
        && double.IsFinite(number)
            ? number
            : null;

    private static CustomFieldProblem? Pattern(JsonElement config)
    {
        var pattern = config.TryGetProperty("pattern", out var raw) && raw.ValueKind == JsonValueKind.String ? raw.GetString() : null;
        return string.IsNullOrEmpty(pattern) || (pattern.Length <= MaxPatternLength && Compiles(pattern))
            ? null
            : new CustomFieldProblem("config.pattern", "pattern_invalid");
    }

    private static bool Compiles(string pattern)
    {
        try
        {
            return Regex.IsMatch(string.Empty, pattern, RegexOptions.None, TimeSpan.FromSeconds(1)) || pattern.Length > 0;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    private static CustomFieldProblem? ReferenceTarget(JsonElement config) =>
        config.TryGetProperty("target_entity", out var target)
        && target.ValueKind == JsonValueKind.String
        && CustomFieldReferences.Targets.Contains(target.GetString(), StringComparer.Ordinal)
            ? null
            : new CustomFieldProblem("config.target_entity", "invalid_reference_target");

    private static CustomFieldProblem? FormulaProblem(CustomFieldDefinition definition, JsonElement config, IReadOnlyList<CustomFieldDefinition> existing)
    {
        const string field = "config.expression";
        IReadOnlyList<string> variables;
        try
        {
            variables = FormulaParser.Parse(Expression(config)).Variables;
        }
        catch (FormulaException exception)
        {
            return new CustomFieldProblem(field, "formula_" + exception.Reason);
        }

        var known = existing.Select(d => d.Key).ToHashSet(StringComparer.Ordinal);
        var standard = CustomFieldEntities.StandardFields(definition.EntityType);
        foreach (var variable in variables)
        {
            var custom = WithoutPrefix(variable);
            if (string.Equals(custom, definition.Key, StringComparison.Ordinal))
            {
                return new CustomFieldProblem(field, "formula_self_reference");
            }

            if (!standard.Contains(variable, StringComparer.Ordinal) && !known.Contains(custom))
            {
                return new CustomFieldProblem(field, "formula_unknown_variable", variable);
            }
        }

        return HasCycle(definition.Key, variables, existing) ? new CustomFieldProblem(field, "formula_cycle") : null;
    }

    private static string Expression(JsonElement config) =>
        config.TryGetProperty("expression", out var value) && value.ValueKind == JsonValueKind.String ? value.GetString()! : string.Empty;

    private static string WithoutPrefix(string name) => name.StartsWith(CustomPrefix, StringComparison.Ordinal) ? name[CustomPrefix.Length..] : name;

    private static bool HasCycle(string key, IReadOnlyList<string> variables, IReadOnlyList<CustomFieldDefinition> existing)
    {
        var graph = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        foreach (var other in existing.Where(d => string.Equals(d.Type, CustomFieldTypes.Formula, StringComparison.Ordinal) && !string.Equals(d.Key, key, StringComparison.Ordinal)))
        {
            graph[other.Key] = Reads(other);
        }

        graph[key] = [.. variables.Select(WithoutPrefix)];
        HashSet<string> visiting = [with(StringComparer.Ordinal)];
        HashSet<string> done = [with(StringComparer.Ordinal)];
        return Visit(key, graph, visiting, done);
    }

    private static List<string> Reads(CustomFieldDefinition definition)
    {
        try
        {
            return [.. FormulaParser.Parse(Expression(CustomFieldJson.ParseObject(definition.ConfigJson))).Variables.Select(WithoutPrefix)];
        }
        catch (FormulaException)
        {
            return [];
        }
    }

    private static bool Visit(string node, Dictionary<string, List<string>> graph, HashSet<string> visiting, HashSet<string> done)
    {
        if (done.Contains(node))
        {
            return false;
        }

        if (!visiting.Add(node))
        {
            return true;
        }

        if (graph[node].Exists(next => graph.ContainsKey(next) && Visit(next, graph, visiting, done)))
        {
            return true;
        }

        _ = visiting.Remove(node);
        _ = done.Add(node);
        return false;
    }
}
