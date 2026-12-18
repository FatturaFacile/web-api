// <copyright file="OvertimeBandDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>The overtime of one rule in a day, a week or a period.</summary>
/// <param name="RuleCode">The code of the rule.</param>
/// <param name="Basis">The basis of the rule.</param>
/// <param name="Minutes">The overtime minutes.</param>
/// <param name="Hours">The overtime hours, with two decimals.</param>
/// <param name="PremiumPercent">The premium of the rule, in percent.</param>
/// <param name="WageTypeCode">The wage type of the rule.</param>
public sealed record OvertimeBandDto(string RuleCode, string Basis, int Minutes, decimal Hours, decimal PremiumPercent, string? WageTypeCode);
