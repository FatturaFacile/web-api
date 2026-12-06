// <copyright file="PasswordRuleResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// The outcome of one password rule.
/// </summary>
/// <param name="Rule">The rule key: "min_length", "mixed_case", "numbers" or "symbols".</param>
/// <param name="Passed">Whether the password satisfies the rule.</param>
public sealed record PasswordRuleResult(
    [property: JsonPropertyName("rule")] string Rule,
    [property: JsonPropertyName("passed")] bool Passed);
