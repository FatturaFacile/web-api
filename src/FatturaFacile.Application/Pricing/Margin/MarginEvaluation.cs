// <copyright file="MarginEvaluation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Pricing.Margin;

/// <summary>
/// The verdict of the guardrail on one line.
/// </summary>
/// <param name="MarginPercent">The gross margin in percent, or <see langword="null"/> when the price is not positive.</param>
/// <param name="Status">The verdict (see <see cref="MarginStatuses"/>).</param>
/// <param name="ThresholdPercent">The minimum margin of the policy, or <see langword="null"/> without a policy.</param>
/// <param name="Cost">The cost the margin was computed against.</param>
/// <param name="BlockOnViolation">Whether the policy blocks a violation.</param>
/// <param name="RequiresApprovalRole">The role the policy asks for to approve an override.</param>
public sealed record MarginEvaluation(
    decimal? MarginPercent,
    string Status,
    decimal? ThresholdPercent,
    decimal Cost,
    bool BlockOnViolation,
    string? RequiresApprovalRole);
