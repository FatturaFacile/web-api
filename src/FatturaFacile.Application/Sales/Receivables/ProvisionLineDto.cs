// <copyright file="ProvisionLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The provision of one aging bucket.
/// </summary>
/// <param name="Key">The bucket.</param>
/// <param name="From">The first day past due.</param>
/// <param name="To">The last day past due.</param>
/// <param name="OpenAmount">The open amount of the bucket.</param>
/// <param name="RatePercent">The rate applied.</param>
/// <param name="Provision">The provision.</param>
/// <param name="IsDefaultRate">Whether the default rate applied.</param>
public sealed record ProvisionLineDto(
    string Key,
    int From,
    int? To,
    [property: FixedScaleDecimal(2)] decimal OpenAmount,
    [property: FixedScaleDecimal(2)] decimal RatePercent,
    [property: FixedScaleDecimal(2)] decimal Provision,
    bool IsDefaultRate);
