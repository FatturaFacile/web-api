// <copyright file="GovTestResults.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>The results of a control test.</summary>
public static class GovTestResults
{
    /// <summary>The control works.</summary>
    public const string Pass = "pass";

    /// <summary>The control works in part.</summary>
    public const string Partial = "partial";

    /// <summary>The control does not work.</summary>
    public const string Fail = "fail";

    /// <summary>Gets every result.</summary>
    public static IReadOnlyList<string> All { get; } = [Pass, Partial, Fail];
}
