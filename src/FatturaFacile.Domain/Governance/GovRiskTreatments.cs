// <copyright file="GovRiskTreatments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>The ways a risk is treated.</summary>
public static class GovRiskTreatments
{
    /// <summary>Reduce the risk with controls.</summary>
    public const string Mitigate = "mitigate";

    /// <summary>Live with the risk.</summary>
    public const string Accept = "accept";

    /// <summary>Gets every treatment.</summary>
    public static IReadOnlyList<string> All { get; } = [Mitigate, Accept, "transfer", "avoid"];
}
