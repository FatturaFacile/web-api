// <copyright file="GovRiskCategories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>The categories of risks.</summary>
public static class GovRiskCategories
{
    /// <summary>Gets every category.</summary>
    public static IReadOnlyList<string> All { get; } = ["strategic", "operational", "financial", "compliance", "it_security", "legal", "reputational", "environmental"];
}
