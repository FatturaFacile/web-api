// <copyright file="ItalianVatPlafondTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// The totals of the monitored declarations.
/// </summary>
/// <param name="Plafond">The ceilings.</param>
/// <param name="Consumed">The consumed amounts.</param>
/// <param name="Residual">What is left.</param>
public sealed record ItalianVatPlafondTotalsDto(
    [property: FixedScaleDecimal(2)] decimal Plafond,
    [property: FixedScaleDecimal(2)] decimal Consumed,
    [property: FixedScaleDecimal(2)] decimal Residual);
