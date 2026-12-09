// <copyright file="CommissionTierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;

namespace FatturaFacile.Application.AgentCommissions.Rules;

/// <summary>
/// A tier of a rule.
/// </summary>
/// <param name="ThresholdFrom">The start, as text with two decimals.</param>
/// <param name="ThresholdTo">The end, as text with two decimals; open when <see langword="null"/>.</param>
/// <param name="Rate">The percentage, as text with four decimals.</param>
public sealed record CommissionTierDto(string ThresholdFrom, string? ThresholdTo, string Rate)
{
    /// <summary>Builds the answer for a tier.</summary>
    /// <param name="tier">The tier.</param>
    /// <returns>The answer.</returns>
    public static CommissionTierDto From(CommissionRuleTier tier)
    {
        ArgumentNullException.ThrowIfNull(tier);
        return new CommissionTierDto(
            DecimalText.Format(tier.ThresholdFrom, DecimalText.AmountScale),
            DecimalText.FormatOrNull(tier.ThresholdTo, DecimalText.AmountScale),
            DecimalText.Format(tier.Rate, DecimalText.RateScale));
    }
}
