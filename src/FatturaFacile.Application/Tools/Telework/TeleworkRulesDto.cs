// <copyright file="TeleworkRulesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Telework;

/// <summary>The limits the calculation was made with.</summary>
/// <param name="ValidFrom">The first day they apply.</param>
/// <param name="TaxLimitPercent">The largest share of telework that keeps the tax treatment.</param>
/// <param name="SocialSecurityThresholdPercent">The share from which social security moves.</param>
/// <param name="MaximumNonReturnDays">The days without return home that are tolerated in a year.</param>
public sealed record TeleworkRulesDto(
    DateOnly ValidFrom,
    decimal TaxLimitPercent,
    decimal SocialSecurityThresholdPercent,
    int MaximumNonReturnDays);
