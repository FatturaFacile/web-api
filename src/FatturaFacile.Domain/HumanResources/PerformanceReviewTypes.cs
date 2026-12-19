// <copyright file="PerformanceReviewTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The types of a performance review.</summary>
public static class PerformanceReviewTypes
{
    /// <summary>The yearly review.</summary>
    public const string Annual = "annual";

    /// <summary>The review in the middle of the year.</summary>
    public const string MidYear = "mid_year";

    /// <summary>The review at the end of the probation.</summary>
    public const string Probation = "probation";

    /// <summary>The review of the readiness for a promotion.</summary>
    public const string PromotionReadiness = "promotion_readiness";

    /// <summary>Gets the types.</summary>
    public static IReadOnlyList<string> All { get; } = [Annual, MidYear, Probation, PromotionReadiness];
}
