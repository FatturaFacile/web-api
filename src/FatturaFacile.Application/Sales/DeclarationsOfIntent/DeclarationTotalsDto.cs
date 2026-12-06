// <copyright file="DeclarationTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.DeclarationsOfIntent;

/// <summary>
/// The totals of the declarations of intent of one direction in a year.
/// </summary>
/// <param name="Count">The number of declarations.</param>
/// <param name="PlafondAmount">The sum of the ceilings.</param>
/// <param name="ConsumedAmount">The sum of the consumed amounts.</param>
public sealed record DeclarationTotalsDto(
    int Count,
    [property: FixedScaleDecimal(2)] decimal PlafondAmount,
    [property: FixedScaleDecimal(2)] decimal ConsumedAmount)
{
    /// <summary>
    /// Gets the sum of the residual ceilings.
    /// </summary>
    [FixedScaleDecimal(2)]
    public decimal ResidualAmount => PlafondAmount - ConsumedAmount;
}
