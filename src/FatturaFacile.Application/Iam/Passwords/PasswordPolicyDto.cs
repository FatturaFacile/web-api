// <copyright file="PasswordPolicyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Domain.Iam;

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// The password rules of a tenant, as shown to the user choosing a password.
/// </summary>
public sealed record PasswordPolicyDto
{
    /// <summary>
    /// Gets the minimum length.
    /// </summary>
    [JsonPropertyName("min_length")]
    public int MinLength { get; init; }

    /// <summary>
    /// Gets a value indicating whether upper and lower case letters are required.
    /// </summary>
    [JsonPropertyName("require_mixed_case")]
    public bool RequireMixedCase { get; init; }

    /// <summary>
    /// Gets a value indicating whether a digit is required.
    /// </summary>
    [JsonPropertyName("require_numbers")]
    public bool RequireNumbers { get; init; }

    /// <summary>
    /// Gets a value indicating whether a symbol is required.
    /// </summary>
    [JsonPropertyName("require_symbols")]
    public bool RequireSymbols { get; init; }

    /// <summary>
    /// Gets the number of previous passwords that cannot be reused.
    /// </summary>
    [JsonPropertyName("history_count")]
    public int HistoryCount { get; init; }

    /// <summary>
    /// Gets the password lifetime in days.
    /// </summary>
    [JsonPropertyName("max_age_days")]
    public int? MaxAgeDays { get; init; }

    /// <summary>
    /// Gets a value indicating whether breached passwords are refused.
    /// </summary>
    [JsonPropertyName("check_breached")]
    public bool CheckBreached { get; init; }

    /// <summary>
    /// Gets the keys of the rules that apply.
    /// </summary>
    [JsonPropertyName("rules")]
    public IReadOnlyList<string> Rules { get; init; } = [];

    /// <summary>
    /// Creates the DTO of a policy.
    /// </summary>
    /// <param name="policy">The policy.</param>
    /// <returns>The DTO.</returns>
    public static PasswordPolicyDto From(SecurityPolicyValues policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        List<string> rules = ["min_length"];
        if (policy.PasswordRequireMixedCase)
        {
            rules.Add("mixed_case");
        }

        if (policy.PasswordRequireNumbers)
        {
            rules.Add("numbers");
        }

        if (policy.PasswordRequireSymbols)
        {
            rules.Add("symbols");
        }

        return new PasswordPolicyDto
        {
            MinLength = policy.PasswordMinLength,
            RequireMixedCase = policy.PasswordRequireMixedCase,
            RequireNumbers = policy.PasswordRequireNumbers,
            RequireSymbols = policy.PasswordRequireSymbols,
            HistoryCount = policy.PasswordHistoryCount,
            MaxAgeDays = policy.PasswordMaxAgeDays,
            CheckBreached = policy.PasswordCheckBreached,
            Rules = rules,
        };
    }
}
