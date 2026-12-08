// <copyright file="FiscalPreviewEnasarcoDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// The computed ENASARCO contribution.
/// </summary>
/// <param name="Rate">The rate.</param>
/// <param name="Commissions">The commissions of the document.</param>
/// <param name="ContributoryBase">The commissions below the ceiling.</param>
/// <param name="Amount">The contribution.</param>
/// <param name="AnnualMaximum">The annual ceiling.</param>
/// <param name="YtdCommissions">The commissions already invoiced.</param>
public sealed record FiscalPreviewEnasarcoDto(
    [property: FixedScaleDecimal(2)] decimal Rate,
    [property: FixedScaleDecimal(2)] decimal Commissions,
    [property: FixedScaleDecimal(2)] decimal ContributoryBase,
    [property: FixedScaleDecimal(2)] decimal Amount,
    [property: FixedScaleDecimal(2)] decimal AnnualMaximum,
    [property: FixedScaleDecimal(2)] decimal YtdCommissions);
