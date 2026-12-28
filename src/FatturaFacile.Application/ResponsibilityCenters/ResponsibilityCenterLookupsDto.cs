// <copyright file="ResponsibilityCenterLookupsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>The lookups of the responsibility center screens.</summary>
/// <param name="CenterTypes">The center types.</param>
/// <param name="PricingRules">The pricing rules.</param>
/// <param name="CostCenters">The active cost centers.</param>
/// <param name="Companies">The companies.</param>
/// <param name="Currencies">The currencies.</param>
public sealed record ResponsibilityCenterLookupsDto(
    IReadOnlyList<string> CenterTypes,
    IReadOnlyList<string> PricingRules,
    IReadOnlyList<CostCenterOptionDto> CostCenters,
    IReadOnlyList<CompanyOptionDto> Companies,
    IReadOnlyList<string> Currencies);
