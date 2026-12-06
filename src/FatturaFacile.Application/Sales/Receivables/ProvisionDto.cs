// <copyright file="ProvisionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The bad debt provision of the receivables.
/// </summary>
/// <param name="AsOf">The day of the calculation.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Lines">The provision by bucket.</param>
/// <param name="TotalOpen">The total open amount.</param>
/// <param name="TotalProvision">The total provision.</param>
/// <param name="NetRealizableValue">The open amount less the provision.</param>
public sealed record ProvisionDto(
    DateOnly AsOf,
    string Currency,
    IReadOnlyList<ProvisionLineDto> Lines,
    [property: FixedScaleDecimal(2)] decimal TotalOpen,
    [property: FixedScaleDecimal(2)] decimal TotalProvision,
    [property: FixedScaleDecimal(2)] decimal NetRealizableValue);
