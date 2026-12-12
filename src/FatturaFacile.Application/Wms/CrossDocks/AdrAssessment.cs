// <copyright file="AdrAssessment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// The outcome of the ADR assessment of a load (Laravel "AdrAssessment").
/// </summary>
/// <param name="HasDangerousGoods">Whether the load carries dangerous goods.</param>
/// <param name="TotalPoints">The ADR points total.</param>
/// <param name="Threshold">The exemption threshold.</param>
/// <param name="RequiresFullAdr">Whether the full ADR rules apply.</param>
/// <param name="Blocked">Whether the goods must not be loaded together.</param>
/// <param name="Violations">The incompatible pairs.</param>
/// <param name="Warnings">The warnings.</param>
public sealed record AdrAssessment(
    bool HasDangerousGoods,
    decimal TotalPoints,
    decimal Threshold,
    bool RequiresFullAdr,
    bool Blocked,
    IReadOnlyList<AdrViolation> Violations,
    IReadOnlyList<AdrWarning> Warnings)
{
    /// <summary>Gets the assessment of a load without dangerous goods.</summary>
    public static AdrAssessment None { get; } = new(HasDangerousGoods: false, TotalPoints: 0m, Threshold: 1000m, RequiresFullAdr: false, Blocked: false, [], []);
}
