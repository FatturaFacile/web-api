// <copyright file="PayableBatchTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The totals of a batch.
/// </summary>
/// <param name="GrossAmount">The sum of the open amounts of the invoices.</param>
/// <param name="SetOffAmount">The credit notes offset.</param>
/// <param name="SkontoSavings">The cash discount taken.</param>
/// <param name="NetAmount">The cash to transfer.</param>
/// <param name="Transfers">The number of transfers.</param>
/// <param name="Lines">The number of invoices.</param>
public sealed record PayableBatchTotalsDto(
    [property: FixedScaleDecimal(2)] decimal GrossAmount,
    [property: FixedScaleDecimal(2)] decimal SetOffAmount,
    [property: FixedScaleDecimal(2)] decimal SkontoSavings,
    [property: FixedScaleDecimal(2)] decimal NetAmount,
    int Transfers,
    int Lines);
