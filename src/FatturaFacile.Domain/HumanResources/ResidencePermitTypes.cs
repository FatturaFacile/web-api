// <copyright file="ResidencePermitTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The kinds of residence permit.</summary>
public static class ResidencePermitTypes
{
    /// <summary>The EU long-term permit, the only one that does not expire.</summary>
    public const string EuLongTerm = "eu_long_term";

    /// <summary>Gets every kind.</summary>
    public static IReadOnlyList<string> All { get; } = ["employment", "self_employment", "family_reasons", "study", "research", EuLongTerm, "eu_blue_card", "other"];
}
