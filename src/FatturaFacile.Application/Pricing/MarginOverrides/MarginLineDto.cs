// <copyright file="MarginLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Pricing.Margin;
using FatturaFacile.Application.Pricing.Resolution;

namespace FatturaFacile.Application.Pricing.MarginOverrides;

/// <summary>
/// The verdict of the margin guardrail on one line of a document. Numbers are decimal strings (margins two decimals, the cost four).
/// </summary>
/// <param name="MarginPercent">The gross margin in percent, or <see langword="null"/> when the price is not positive.</param>
/// <param name="Status">The verdict: OK, WARNING or BLOCKED.</param>
/// <param name="ThresholdPercent">The minimum margin of the applicable policy.</param>
/// <param name="Cost">The cost the margin was computed against.</param>
/// <param name="BlockOnViolation">Whether the policy blocks a violation.</param>
/// <param name="RequiresApprovalRole">The role the policy asks for to approve an override.</param>
public sealed record MarginLineDto(
    string? MarginPercent,
    string Status,
    string? ThresholdPercent,
    string Cost,
    bool BlockOnViolation,
    string? RequiresApprovalRole)
{
    /// <summary>
    /// Builds the view of an evaluation.
    /// </summary>
    /// <param name="evaluation">The evaluation.</param>
    /// <returns>The view.</returns>
    public static MarginLineDto From(MarginEvaluation evaluation)
    {
        ArgumentNullException.ThrowIfNull(evaluation);
        return new MarginLineDto(
            PricingMath.Format(evaluation.MarginPercent, 2),
            evaluation.Status,
            PricingMath.Format(evaluation.ThresholdPercent, 2),
            PricingMath.Format(evaluation.Cost, 4),
            evaluation.BlockOnViolation,
            evaluation.RequiresApprovalRole);
    }
}
