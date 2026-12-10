// <copyright file="RegionCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// The region where a model processes the data (Laravel "RegionCode").
/// </summary>
public static class RegionCodes
{
    /// <summary>Switzerland.</summary>
    public const string Ch = "CH";

    /// <summary>The European Union.</summary>
    public const string Eu = "EU";

    /// <summary>The United States.</summary>
    public const string Us = "US";

    /// <summary>The longest value.</summary>
    public const int MaxLength = 2;

    /// <summary>Gets every region.</summary>
    public static IReadOnlyList<string> All { get; } = [Ch, Eu, Us];

    /// <summary>Gets the value of the allowed regions of a policy that opens a region: CH and EU by name, the United States only with GLOBAL.</summary>
    /// <param name="region">The region.</param>
    /// <returns>The key in the allowed regions of the policy.</returns>
    public static string PolicyKey(string region) => string.Equals(region, Us, StringComparison.Ordinal) ? "GLOBAL" : region;

    /// <summary>Determines whether a region is Swiss or European: the only ones confidential data may reach in the cloud.</summary>
    /// <param name="region">The region.</param>
    /// <returns>True for CH and EU.</returns>
    public static bool IsSovereign(string region) => string.Equals(region, Ch, StringComparison.Ordinal) || string.Equals(region, Eu, StringComparison.Ordinal);
}
