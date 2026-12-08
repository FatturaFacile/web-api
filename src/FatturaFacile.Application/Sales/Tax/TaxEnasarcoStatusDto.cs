// <copyright file="TaxEnasarcoStatusDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// The ENASARCO status of a year.
/// </summary>
/// <param name="ContactId">The principal.</param>
/// <param name="Year">The year.</param>
/// <param name="Rate">The rate.</param>
/// <param name="YtdCommissions">The commissions invoiced.</param>
/// <param name="AnnualMaximum">The commission ceiling.</param>
/// <param name="RemainingCap">The ceiling still available.</param>
/// <param name="AnnualMinimum">The minimum contribution.</param>
/// <param name="YtdContributions">The contributions withheld.</param>
/// <param name="Shortfall">The minimum not yet covered.</param>
public sealed record TaxEnasarcoStatusDto(
    Guid ContactId,
    int Year,
    [property: FixedScaleDecimal(2)] decimal Rate,
    [property: FixedScaleDecimal(2)] decimal YtdCommissions,
    [property: FixedScaleDecimal(2)] decimal AnnualMaximum,
    [property: FixedScaleDecimal(2)] decimal RemainingCap,
    [property: FixedScaleDecimal(2)] decimal AnnualMinimum,
    [property: FixedScaleDecimal(2)] decimal YtdContributions,
    [property: FixedScaleDecimal(2)] decimal Shortfall);
