// <copyright file="RosterIssue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>A finding of the roster compliance rules: a rule code, its severity and the figures behind it.</summary>
public sealed record RosterIssue
{
    /// <summary>Gets the severity (see <see cref="RosterIssueSeverities"/>).</summary>
    [JsonPropertyName("severity")]
    public string Severity { get; init; } = RosterIssueSeverities.Warning;

    /// <summary>Gets the rule code, for example CH.DAILY_REST_11H.</summary>
    [JsonPropertyName("rule_code")]
    public string RuleCode { get; init; } = string.Empty;

    /// <summary>Gets the translation key of the finding.</summary>
    [JsonPropertyName("translation_key")]
    public string TranslationKey { get; init; } = string.Empty;

    /// <summary>Gets the figures of the finding (minutes, dates, identifiers).</summary>
    [JsonPropertyName("params")]
    public IReadOnlyDictionary<string, object?> Params { get; init; } = new Dictionary<string, object?>(StringComparer.Ordinal);

    /// <summary>Gets a value indicating whether the finding refuses the assignment.</summary>
    [JsonIgnore]
    public bool IsBlocking => string.Equals(Severity, RosterIssueSeverities.BlockingError, StringComparison.Ordinal);

    /// <summary>Creates a finding that refuses the assignment.</summary>
    /// <param name="ruleCode">The rule code.</param>
    /// <param name="values">The figures of the finding.</param>
    /// <returns>The finding.</returns>
    public static RosterIssue Blocking(string ruleCode, params (string Key, object? Value)[] values)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ruleCode);
        ArgumentNullException.ThrowIfNull(values);
        return Create(RosterIssueSeverities.BlockingError, ruleCode, values);
    }

    /// <summary>Creates a finding the planner decides on.</summary>
    /// <param name="ruleCode">The rule code.</param>
    /// <param name="values">The figures of the finding.</param>
    /// <returns>The finding.</returns>
    public static RosterIssue Warning(string ruleCode, params (string Key, object? Value)[] values)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ruleCode);
        ArgumentNullException.ThrowIfNull(values);
        return Create(RosterIssueSeverities.Warning, ruleCode, values);
    }

    private static RosterIssue Create(string severity, string ruleCode, (string Key, object? Value)[] values)
    {
        var figures = new Dictionary<string, object?>(StringComparer.Ordinal);
        foreach (var (key, value) in values)
        {
            figures[key] = value;
        }

        return new RosterIssue
        {
            Severity = severity,
            RuleCode = ruleCode,
            TranslationKey = "SHIFT_PLANNING.RULE_" + ruleCode.Replace('.', '_'),
            Params = figures,
        };
    }
}
