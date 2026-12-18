// <copyright file="OvertimeTierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>The overtime paid with one rule.</summary>
/// <param name="RuleCode">The code of the overtime rule.</param>
/// <param name="Basis">The basis of the rule (daily or weekly).</param>
/// <param name="Minutes">The overtime minutes.</param>
/// <param name="PremiumPercent">The premium, in percent.</param>
/// <param name="WageTypeCode">The wage type.</param>
public sealed record OvertimeTierDto(string? RuleCode, string? Basis, int Minutes, decimal? PremiumPercent, string? WageTypeCode)
{
    /// <summary>Gets the overtime hours, with two decimals.</summary>
    public decimal Hours => PayableHoursDto.HoursOf(Minutes);
}
