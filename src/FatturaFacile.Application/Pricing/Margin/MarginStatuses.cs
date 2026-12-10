// <copyright file="MarginStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Pricing.Margin;

/// <summary>
/// The verdicts of the margin guardrail.
/// </summary>
public static class MarginStatuses
{
    /// <summary>The margin meets the policy.</summary>
    public const string Ok = "OK";

    /// <summary>The margin is within the warning band above the minimum, or below a policy that does not block.</summary>
    public const string Warning = "WARNING";

    /// <summary>The margin is below a policy that blocks.</summary>
    public const string Blocked = "BLOCKED";
}
