// <copyright file="GovFindingSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>Where a finding comes from.</summary>
public static class GovFindingSources
{
    /// <summary>An internal audit.</summary>
    public const string Audit = "audit";

    /// <summary>A failed or partial control test.</summary>
    public const string ControlTest = "control_test";

    /// <summary>Gets every source.</summary>
    public static IReadOnlyList<string> All { get; } = [Audit, ControlTest, "self_assessment", "external"];
}
