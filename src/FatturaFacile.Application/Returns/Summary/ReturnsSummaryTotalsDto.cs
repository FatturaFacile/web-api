// <copyright file="ReturnsSummaryTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.Summary;

/// <summary>
/// The totals of the returns dashboard. The warranty claims and the supplier returns are counted from the slices that add them.
/// </summary>
/// <param name="RmaCount">The returns requested in the period, rejected ones not counted.</param>
/// <param name="OpenRmaCount">The returns still being worked on.</param>
/// <param name="RefundValue">The value refunded by the returns settled in the period.</param>
/// <param name="OpenWarrantyClaims">The open warranty claims.</param>
/// <param name="ActiveWarranties">The active warranties not yet ended.</param>
/// <param name="OpenSupplierReturns">The open supplier returns.</param>
/// <param name="SupplierCreditExpected">The credit expected from the suppliers.</param>
public sealed record ReturnsSummaryTotalsDto(
    int RmaCount,
    int OpenRmaCount,
    decimal RefundValue,
    int OpenWarrantyClaims,
    int ActiveWarranties,
    int OpenSupplierReturns,
    decimal SupplierCreditExpected);
