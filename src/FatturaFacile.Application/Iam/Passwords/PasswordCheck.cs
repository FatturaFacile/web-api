// <copyright file="PasswordCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// The evaluation of a password against a security policy.
/// </summary>
/// <param name="Valid">Whether every rule passed.</param>
/// <param name="Score">The strength from 0 (very weak) to 4 (very strong).</param>
/// <param name="Strength">The strength label.</param>
/// <param name="Checklist">The outcome of each rule.</param>
public sealed record PasswordCheck(
    [property: JsonPropertyName("valid")] bool Valid,
    [property: JsonPropertyName("score")] int Score,
    [property: JsonPropertyName("strength")] string Strength,
    [property: JsonPropertyName("checklist")] IReadOnlyList<PasswordRuleResult> Checklist);
