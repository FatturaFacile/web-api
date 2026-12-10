// <copyright file="ContractAuthoringLimits.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// The size limits of the authoring forms.
/// </summary>
public static class ContractAuthoringLimits
{
    /// <summary>Longest clause or fallback text.</summary>
    public const int BodyMaxLength = 100000;

    /// <summary>Highest fallback rank.</summary>
    public const int MaxFallbackRank = 50;
}
