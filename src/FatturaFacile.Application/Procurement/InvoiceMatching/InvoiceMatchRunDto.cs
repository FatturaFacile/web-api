// <copyright file="InvoiceMatchRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// A matching run of a supplier invoice (Laravel "InvoiceMatchRunResource").
/// </summary>
/// <param name="Id">The run.</param>
/// <param name="PassiveInvoiceId">The supplier invoice.</param>
/// <param name="InvoiceNumber">The number of the invoice.</param>
/// <param name="InvoiceDate">The date of the invoice.</param>
/// <param name="InvoiceDueDate">The due date of the invoice.</param>
/// <param name="InvoiceTotalAmount">The total of the invoice.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierName">The name of the supplier.</param>
/// <param name="PurchaseOrderId">The purchase order.</param>
/// <param name="PoNumber">The number of the purchase order.</param>
/// <param name="MatchType">The kind of matching.</param>
/// <param name="Status">The outcome.</param>
/// <param name="IsBlocking">Whether the run blocks the payment.</param>
/// <param name="Trigger">What started the run.</param>
/// <param name="ReferenceSource">Where the order reference came from.</param>
/// <param name="ReferenceValue">The order reference.</param>
/// <param name="Currency">The currency.</param>
/// <param name="OrderedTotal">The ordered value.</param>
/// <param name="ReceivedTotal">The received value.</param>
/// <param name="InvoicedTotal">The invoiced net.</param>
/// <param name="VarianceAmount">The variance.</param>
/// <param name="VariancePercent">The variance in percent.</param>
/// <param name="GrIrAmount">The accrual the invoice clears.</param>
/// <param name="PriceVarianceAmount">The part of the invoice that is not an accrual.</param>
/// <param name="LineCount">The lines compared.</param>
/// <param name="DiscrepancyCount">The discrepant lines.</param>
/// <param name="IsCurrent">Whether this is the latest run of the invoice.</param>
/// <param name="Reasons">The discrepancy reasons.</param>
/// <param name="ToleranceSnapshot">The tolerances applied.</param>
/// <param name="EvaluatedAt">When the invoice was evaluated.</param>
/// <param name="BlockedAt">When the payment was blocked.</param>
/// <param name="ReleasedAt">When the block was lifted.</param>
/// <param name="Lines">The lines (a single run only).</param>
/// <param name="Resolutions">The resolutions (a single run only).</param>
public sealed record InvoiceMatchRunDto(
    Guid Id,
    Guid PassiveInvoiceId,
    string? InvoiceNumber,
    DateOnly? InvoiceDate,
    DateOnly? InvoiceDueDate,
    [property: FixedScaleDecimal(2)] decimal? InvoiceTotalAmount,
    Guid? SupplierId,
    string? SupplierName,
    Guid? PurchaseOrderId,
    string? PoNumber,
    string MatchType,
    string Status,
    bool IsBlocking,
    string Trigger,
    string ReferenceSource,
    string? ReferenceValue,
    string? Currency,
    [property: FixedScaleDecimal(2)] decimal OrderedTotal,
    [property: FixedScaleDecimal(2)] decimal ReceivedTotal,
    [property: FixedScaleDecimal(2)] decimal InvoicedTotal,
    [property: FixedScaleDecimal(2)] decimal VarianceAmount,
    [property: FixedScaleDecimal(2)] decimal VariancePercent,
    [property: FixedScaleDecimal(2)] decimal GrIrAmount,
    [property: FixedScaleDecimal(2)] decimal PriceVarianceAmount,
    int LineCount,
    int DiscrepancyCount,
    bool IsCurrent,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? Reasons,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? ToleranceSnapshot,
    DateTime EvaluatedAt,
    DateTime? BlockedAt,
    DateTime? ReleasedAt,
    IReadOnlyList<InvoiceMatchLineDto>? Lines,
    IReadOnlyList<InvoiceMatchResolutionDto>? Resolutions);
