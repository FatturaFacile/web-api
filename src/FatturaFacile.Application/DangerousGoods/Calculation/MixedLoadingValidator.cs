// <copyright file="MixedLoadingValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;

namespace FatturaFacile.Application.DangerousGoods.Calculation;

/// <summary>The mixed loading check of ADR 7.5.2 and of the storage rules.</summary>
public static class MixedLoadingValidator
{
    /// <summary>The prohibited rule.</summary>
    public const string Prohibited = "prohibited";

    /// <summary>The conditional segregation rule.</summary>
    public const string Conditional = "conditional_segregation";

    /// <summary>Checks every pair of lines; the strictest rule of a pair wins.</summary>
    /// <param name="lines">The classified lines.</param>
    /// <param name="rules">The rules in force.</param>
    /// <returns>The violations.</returns>
    public static IReadOnlyList<AdrViolationDto> Validate(IReadOnlyList<AdrLine> lines, IReadOnlyList<AdrMixedLoadingRule> rules)
    {
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(rules);
        var lookup = new Dictionary<(string, string), AdrMixedLoadingRule>();
        foreach (var rule in rules)
        {
            var a = NormalizeClass(rule.ClassA) ?? rule.ClassA;
            var b = NormalizeClass(rule.ClassB) ?? rule.ClassB;
            foreach (var key in new[] { (a, b), (b, a) })
            {
                if (!lookup.TryGetValue(key, out var current) || Severity(rule.Rule) > Severity(current.Rule))
                {
                    lookup[key] = rule;
                }
            }
        }

        var violations = new List<AdrViolationDto>();
        for (var i = 0; i < lines.Count; i++)
        {
            for (var j = i + 1; j < lines.Count; j++)
            {
                var worst = (from a in Tokens(lines[i])
                             from b in Tokens(lines[j])
                             let rule = lookup.GetValueOrDefault((a, b))
                             where rule is not null && Severity(rule.Rule) > 0
                             orderby Severity(rule.Rule) descending
                             select new AdrViolationDto(lines[i].Key, lines[j].Key, a, b, rule.Rule, rule.ReasonCode, rule.Source)).FirstOrDefault();
                if (worst is not null)
                {
                    violations.Add(worst);
                }
            }
        }

        return violations;
    }

    private static int Severity(string rule) => rule switch
    {
        Prohibited => 2,
        Conditional => 1,
        _ => 0,
    };

    private static string? NormalizeClass(string label)
    {
        var numeric = new string([.. label.Trim().TakeWhile(c => char.IsAsciiDigit(c) || c == '.')]).TrimEnd('.');
        var normalized = numeric.StartsWith("1.", StringComparison.Ordinal) ? "1" : numeric;
        return normalized.Length == 0 ? null : normalized;
    }

    private static IEnumerable<string> Tokens(AdrLine line) =>
        string.Equals(line.HazardClass, "1", StringComparison.Ordinal) && line.ClassificationCode?.ToUpperInvariant().EndsWith('S') == true
            ? []
            : new[] { line.HazardClass }.Concat(line.Labels).Select(NormalizeClass).OfType<string>().Distinct(StringComparer.Ordinal);
}
