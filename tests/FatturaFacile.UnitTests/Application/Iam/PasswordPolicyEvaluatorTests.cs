// <copyright file="PasswordPolicyEvaluatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Passwords;
using FatturaFacile.Domain.Iam;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class PasswordPolicyEvaluatorTests
{
    [Fact]
    public void Evaluate_ChecksEveryRuleOfTheDefaultPolicy()
    {
        var check = PasswordPolicyEvaluator.Evaluate("abc", SecurityPolicyValues.Default);

        Assert.False(check.Valid);
        Assert.Equal(["min_length", "mixed_case", "numbers", "symbols"], check.Checklist.Select(r => r.Rule));
        Assert.All(check.Checklist, r => Assert.False(r.Passed));
    }

    [Fact]
    public void Evaluate_AcceptsAStrongPassword()
    {
        var check = PasswordPolicyEvaluator.Evaluate("Str0ng!Passw0rd#", SecurityPolicyValues.Default);

        Assert.True(check.Valid);
        Assert.Equal(4, check.Score);
        Assert.Equal("very_strong", check.Strength);
    }

    [Fact]
    public void Evaluate_SkipsTheRulesTheTenantSwitchedOff()
    {
        var policy = SecurityPolicyValues.Default with { PasswordRequireMixedCase = false, PasswordRequireNumbers = false, PasswordRequireSymbols = false, PasswordMinLength = 4 };

        var check = PasswordPolicyEvaluator.Evaluate("abcd", policy);

        Assert.True(check.Valid);
        Assert.Single(check.Checklist);
    }

    [Theory]
    [InlineData(null, 0, "very_weak")]
    [InlineData("", 0, "very_weak")]
    [InlineData("abc", 1, "weak")]
    [InlineData("abcdefgh", 1, "weak")]
    [InlineData("abcdefg1", 2, "fair")]
    [InlineData("Abcdefg1", 3, "strong")]
    [InlineData("Abcdefg1!", 4, "very_strong")]
    public void Evaluate_ScoresTheStrength(string? password, int score, string label)
    {
        var check = PasswordPolicyEvaluator.Evaluate(password, SecurityPolicyValues.Default);

        Assert.Equal(score, check.Score);
        Assert.Equal(label, check.Strength);
    }

    [Fact]
    public void Evaluate_NullPolicyThrows() => Assert.Throws<ArgumentNullException>(() => PasswordPolicyEvaluator.Evaluate("x", null!));
}
