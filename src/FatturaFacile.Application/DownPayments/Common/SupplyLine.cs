// <copyright file="SupplyLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// A line of the supply of a contract source: what the final invoice bills.
/// </summary>
/// <param name="Description">The description.</param>
/// <param name="VatRate">The VAT rate in percent.</param>
/// <param name="Net">The net.</param>
public sealed record SupplyLine(
    string Description,
    [property: FixedScaleDecimal(2)] decimal VatRate,
    [property: FixedScaleDecimal(2)] decimal Net);
