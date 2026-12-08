// <copyright file="FiscalPreviewStampDutyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// The computed stamp duty.
/// </summary>
/// <param name="Applied">Whether it is due.</param>
/// <param name="Amount">The amount.</param>
/// <param name="ChargedToCustomer">Whether the customer pays it.</param>
/// <param name="ExemptBase">The amount counting towards the threshold.</param>
public sealed record FiscalPreviewStampDutyDto(
    bool Applied,
    [property: FixedScaleDecimal(2)] decimal Amount,
    bool ChargedToCustomer,
    [property: FixedScaleDecimal(2)] decimal ExemptBase);
