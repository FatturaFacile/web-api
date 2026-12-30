// <copyright file="ReceivablesKpisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The key figures of the receivables dashboard.
/// </summary>
/// <param name="TotalExposure">The sum of the positive exposures of the customers with open items.</param>
/// <param name="TotalOpen">The total open amount.</param>
/// <param name="OverdueAmount">The overdue amount.</param>
/// <param name="Over90">The amount more than 90 days overdue.</param>
/// <param name="Dso">The days sales outstanding.</param>
/// <param name="BadDebtProvision">The provision that is due.</param>
/// <param name="NetRealizableValue">The open amount less the provision.</param>
/// <param name="BlockedCustomers">The customers that cannot place orders.</param>
/// <param name="ActiveOverrides">The credit overrides in force.</param>
public sealed record ReceivablesKpisDto(
    [property: FixedScaleDecimal(2)] decimal TotalExposure,
    [property: FixedScaleDecimal(2)] decimal TotalOpen,
    [property: FixedScaleDecimal(2)] decimal OverdueAmount,
    [property: FixedScaleDecimal(2), JsonPropertyName("over_90")] decimal Over90,
    string? Dso,
    [property: FixedScaleDecimal(2)] decimal BadDebtProvision,
    [property: FixedScaleDecimal(2)] decimal NetRealizableValue,
    int BlockedCustomers,
    int ActiveOverrides);
