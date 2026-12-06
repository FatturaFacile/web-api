// <copyright file="ThreeWayMatchLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Procurement.ThreeWayMatching;

/// <summary>
/// A three-way match log (Laravel "ThreeWayMatchLogResource").
/// </summary>
/// <param name="Id">The log.</param>
/// <param name="PurchaseOrderId">The purchase order.</param>
/// <param name="PoNumber">The number of the purchase order.</param>
/// <param name="PurchaseReceiptId">The goods receipt.</param>
/// <param name="PassiveInvoiceId">The supplier invoice.</param>
/// <param name="MatchStatus">The status.</param>
/// <param name="PoTotalAmount">The net value of the order.</param>
/// <param name="GrnTotalAmount">The value of the goods received.</param>
/// <param name="InvoiceTotalAmount">The net amount of the invoice.</param>
/// <param name="VarianceAmount">The variance.</param>
/// <param name="VariancePercentage">The variance in percent.</param>
/// <param name="DiscrepancyDetails">The discrepancy details.</param>
/// <param name="EvaluatedAt">When the match ran.</param>
public sealed record ThreeWayMatchLogDto(
    Guid Id,
    Guid PurchaseOrderId,
    string? PoNumber,
    Guid PurchaseReceiptId,
    Guid PassiveInvoiceId,
    string MatchStatus,
    [property: FixedScaleDecimal(2)] decimal PoTotalAmount,
    [property: FixedScaleDecimal(2)] decimal GrnTotalAmount,
    [property: FixedScaleDecimal(2)] decimal InvoiceTotalAmount,
    [property: FixedScaleDecimal(2)] decimal VarianceAmount,
    [property: FixedScaleDecimal(2)] decimal VariancePercentage,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? DiscrepancyDetails,
    DateTime EvaluatedAt);
