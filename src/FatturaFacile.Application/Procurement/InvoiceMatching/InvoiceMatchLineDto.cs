// <copyright file="InvoiceMatchLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// A line of a matching run (Laravel "InvoiceMatchLineResource").
/// </summary>
/// <param name="Id">The line.</param>
/// <param name="LineNumber">The position of the line in the run.</param>
/// <param name="Description">The description of the invoice line.</param>
/// <param name="PurchaseOrderLineId">The order line.</param>
/// <param name="PassiveInvoiceLineId">The invoice line.</param>
/// <param name="Status">The outcome.</param>
/// <param name="IsBlocking">Whether the line is a discrepancy.</param>
/// <param name="ReceiptRequired">Whether the goods have to be received before they are billed.</param>
/// <param name="OrderedQuantity">The quantity ordered.</param>
/// <param name="ReceivedQuantity">The quantity received.</param>
/// <param name="PreviouslyInvoicedQuantity">The quantity billed before.</param>
/// <param name="InvoicedQuantity">The quantity invoiced.</param>
/// <param name="OrderedUnitPrice">The price of the order.</param>
/// <param name="InvoicedUnitPrice">The price invoiced.</param>
/// <param name="QuantityVariance">The quantity above the billable one.</param>
/// <param name="PriceVariance">The price variance.</param>
/// <param name="PriceVariancePercent">The price variance in percent.</param>
/// <param name="AmountVariance">The amount variance.</param>
/// <param name="AllowedQuantityVariance">The quantity variance allowed.</param>
/// <param name="AllowedAmountVariance">The amount variance allowed.</param>
/// <param name="GrIrAmount">The accrual the line clears.</param>
/// <param name="ToleranceRuleId">The tolerance rule applied.</param>
/// <param name="Reasons">The discrepancy reasons.</param>
public sealed record InvoiceMatchLineDto(
    Guid Id,
    int LineNumber,
    string? Description,
    Guid? PurchaseOrderLineId,
    Guid? PassiveInvoiceLineId,
    string Status,
    bool IsBlocking,
    bool ReceiptRequired,
    [property: FixedScaleDecimal(4)] decimal OrderedQuantity,
    [property: FixedScaleDecimal(4)] decimal ReceivedQuantity,
    [property: FixedScaleDecimal(4)] decimal PreviouslyInvoicedQuantity,
    [property: FixedScaleDecimal(4)] decimal InvoicedQuantity,
    [property: FixedScaleDecimal(6)] decimal OrderedUnitPrice,
    [property: FixedScaleDecimal(6)] decimal InvoicedUnitPrice,
    [property: FixedScaleDecimal(4)] decimal QuantityVariance,
    [property: FixedScaleDecimal(6)] decimal PriceVariance,
    [property: FixedScaleDecimal(2)] decimal PriceVariancePercent,
    [property: FixedScaleDecimal(2)] decimal AmountVariance,
    [property: FixedScaleDecimal(4)] decimal AllowedQuantityVariance,
    [property: FixedScaleDecimal(2)] decimal AllowedAmountVariance,
    [property: FixedScaleDecimal(2)] decimal GrIrAmount,
    Guid? ToleranceRuleId,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? Reasons);
