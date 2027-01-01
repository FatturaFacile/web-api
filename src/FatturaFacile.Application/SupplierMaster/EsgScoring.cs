// <copyright file="EsgScoring.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Scores questionnaire answers from 0 to 100 (Laravel "EsgScoringService").</summary>
public static class EsgScoring
{
    private static readonly string[] Pillars = ["E", "S", "G", "C"];

    /// <summary>Scores one answer.</summary>
    /// <param name="question">The question.</param>
    /// <param name="values">The answer values as text; empty when unanswered.</param>
    /// <param name="hasEvidence">Whether an evidence file is linked.</param>
    /// <returns>The score, or <see langword="null"/> when unanswered.</returns>
    public static decimal? Score(EsgQuestion question, IReadOnlyList<string> values, bool hasEvidence)
    {
        ArgumentNullException.ThrowIfNull(question);
        ArgumentNullException.ThrowIfNull(values);
        var isFile = string.Equals(question.QuestionType, "file", StringComparison.Ordinal);
        if (values.Count == 0 || values.All(string.IsNullOrEmpty))
        {
            return isFile && hasEvidence ? 100m : null;
        }

        var score = question.QuestionType switch
        {
            "boolean" => IsTrue(values[0]) ? 100m : 0m,
            "single_choice" => OptionScore(question, values[0]),
            "multiple_choice" => Math.Min(100m, values.Sum(v => OptionScore(question, v))),
            "numeric" => NumericScore(question.NumericRules, values[0]),
            _ => hasEvidence || IsTrue(values[0]) ? 100m : 0m,
        };
        return Math.Round(score, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>Computes the pillar scores and the overall score.</summary>
    /// <param name="scores">The answer scores by question.</param>
    /// <returns>The pillar scores and the overall score.</returns>
    public static (IReadOnlyDictionary<string, decimal?> Pillars, decimal? Overall) Summarise(IReadOnlyDictionary<Guid, decimal?> scores)
    {
        ArgumentNullException.ThrowIfNull(scores);
        var pillars = new Dictionary<string, decimal?>(StringComparer.Ordinal);
        foreach (var pillar in Pillars)
        {
            var weighted = 0m;
            var weights = 0m;
            foreach (var question in EsgCatalog.Questions.Where(q => string.Equals(q.Pillar, pillar, StringComparison.Ordinal)))
            {
                var score = scores.GetValueOrDefault(question.Id);
                if (score is null && !question.IsRequired)
                {
                    continue;
                }

                weighted += (score ?? 0m) * question.Weight;
                weights += question.Weight;
            }

            pillars[pillar] = weights > 0m ? Math.Round(weighted / weights, 2, MidpointRounding.AwayFromZero) : null;
        }

        var available = pillars.Values.OfType<decimal>().ToList();
        return (pillars, available.Count == 0 ? null : Math.Round(available.Average(), 2, MidpointRounding.AwayFromZero));
    }

    /// <summary>Reads the answer of a request as a list of texts.</summary>
    /// <param name="value">The JSON value.</param>
    /// <returns>The texts; empty for an absent or null value.</returns>
    public static IReadOnlyList<string> Values(JsonElement? value)
    {
        if (value is not { } element || element.ValueKind == JsonValueKind.Null || element.ValueKind == JsonValueKind.Undefined)
        {
            return [];
        }

        if (element.ValueKind != JsonValueKind.Array)
        {
            return [Text(element)];
        }

        var values = new List<string>(element.GetArrayLength());
        for (var i = 0; i < element.GetArrayLength(); i++)
        {
            values.Add(Text(element[i]));
        }

        return values;
    }

    private static string Text(JsonElement element) =>
        element.ValueKind == JsonValueKind.String ? element.GetString() ?? string.Empty : element.GetRawText();

    private static bool IsTrue(string value) =>
        value.Equals("true", StringComparison.OrdinalIgnoreCase) || value.Equals("1", StringComparison.Ordinal) || value.Equals("yes", StringComparison.OrdinalIgnoreCase);

    private static decimal OptionScore(EsgQuestion question, string value) =>
        question.Options?.FirstOrDefault(o => string.Equals(o.Value, value, StringComparison.Ordinal))?.Score ?? 0m;

    private static decimal NumericScore(EsgNumericRules? rules, string text)
    {
        if (rules is null || rules.Max <= rules.Min || !decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
        {
            return 0m;
        }

        var ratio = Math.Clamp((value - rules.Min) / (rules.Max - rules.Min), 0m, 1m);
        return (rules.HigherIsBetter ? ratio : 1m - ratio) * 100m;
    }
}
