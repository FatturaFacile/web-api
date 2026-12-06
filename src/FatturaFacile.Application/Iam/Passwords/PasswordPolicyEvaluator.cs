// <copyright file="PasswordPolicyEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// Evaluates passwords against a <see cref="SecurityPolicyValues"/> and scores their strength.
/// </summary>
public static class PasswordPolicyEvaluator
{
    /// <summary>
    /// Gets the strength labels, indexed by score.
    /// </summary>
    public static IReadOnlyList<string> StrengthLabels { get; } = ["very_weak", "weak", "fair", "strong", "very_strong"];

    /// <summary>
    /// Evaluates a password.
    /// </summary>
    /// <param name="password">The candidate; <see langword="null"/> is treated as empty.</param>
    /// <param name="policy">The policy.</param>
    /// <returns>The evaluation.</returns>
    public static PasswordCheck Evaluate(string? password, SecurityPolicyValues policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        var value = password ?? string.Empty;
        var hasLower = value.Any(char.IsLower);
        var hasUpper = value.Any(char.IsUpper);
        var hasDigit = value.Any(char.IsDigit);
        var hasSymbol = value.Any(c => !char.IsLetterOrDigit(c));

        List<PasswordRuleResult> checklist = [new("min_length", value.Length >= policy.PasswordMinLength)];
        if (policy.PasswordRequireMixedCase)
        {
            checklist.Add(new PasswordRuleResult("mixed_case", hasLower && hasUpper));
        }

        if (policy.PasswordRequireNumbers)
        {
            checklist.Add(new PasswordRuleResult("numbers", hasDigit));
        }

        if (policy.PasswordRequireSymbols)
        {
            checklist.Add(new PasswordRuleResult("symbols", hasSymbol));
        }

        var score = Score(value, hasLower && hasUpper, hasDigit, hasSymbol);
        return new PasswordCheck(checklist.TrueForAll(r => r.Passed), score, StrengthLabels[score], checklist);
    }

    private static int Score(string value, bool mixedCase, bool digit, bool symbol)
    {
        if (value.Length == 0)
        {
            return 0;
        }

        var classes = new[] { mixedCase, digit, symbol, value.Any(char.IsLetter) };
        var points = classes.Count(present => present);
        if (value.Length >= 12)
        {
            points += 2;
        }
        else if (value.Length >= 8)
        {
            points++;
        }

        return points switch
        {
            <= 2 => 1,
            3 => 2,
            4 => 3,
            _ => 4,
        };
    }
}
