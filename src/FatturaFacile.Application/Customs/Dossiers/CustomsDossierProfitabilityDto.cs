// <copyright file="CustomsDossierProfitabilityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Revenue, costs and margin of a dossier, rounded to two decimals.</summary>
/// <param name="Currency">The currency of the dossier.</param>
/// <param name="Revenue">The revenue.</param>
/// <param name="DirectCosts">The direct costs.</param>
/// <param name="IndirectCosts">The indirect costs.</param>
/// <param name="ContributionMargin">Revenue less direct costs.</param>
/// <param name="Result">Contribution margin less indirect costs.</param>
/// <param name="MarginPercent">The result over the revenue, in percent; 0 without revenue.</param>
public sealed record CustomsDossierProfitabilityDto(
    string Currency,
    decimal Revenue,
    decimal DirectCosts,
    decimal IndirectCosts,
    decimal ContributionMargin,
    decimal Result,
    decimal MarginPercent);
