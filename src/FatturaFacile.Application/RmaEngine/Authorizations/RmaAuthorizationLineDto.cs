// <copyright file="RmaAuthorizationLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.RmaEngine.Eligibility;
using FatturaFacile.Domain.RmaEngine;

namespace FatturaFacile.Application.RmaEngine.Authorizations;

/// <summary>
/// A line of an RMA authorisation of the RMA engine (Laravel "RmaLineResource").
/// </summary>
/// <param name="Id">The line.</param>
/// <param name="OriginalOrderLineId">The sales order line of the original sale.</param>
/// <param name="OriginalInvoiceLineId">The invoice line of the original sale.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Description">The description.</param>
/// <param name="SupplierId">The supplier of the lot.</param>
/// <param name="LotOrSerialId">The stock lot the line refers to.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="SerialNumber">The serial number.</param>
/// <param name="RequestedQty">The quantity the customer asks to return.</param>
/// <param name="ApprovedQty">The quantity customer service approved.</param>
/// <param name="ReceivedQty">The quantity the warehouse received.</param>
/// <param name="UnitPrice">The price per unit the customer paid, net of VAT.</param>
/// <param name="TaxRate">The VAT rate.</param>
/// <param name="ReturnReasonCode">Why the line comes back.</param>
/// <param name="RestockingFeePercent">The restocking fee, in percent.</param>
/// <param name="PhotoAttachments">The photos of the line.</param>
/// <param name="InspectionDisposition">The disposition of the inspected goods.</param>
/// <param name="DispositionWarehouseId">The warehouse the goods were booked into.</param>
/// <param name="InspectionNotes">The notes of the inspection.</param>
/// <param name="FinancialResolution">The financial resolution of the line.</param>
/// <param name="RestockingFeeAmount">The restocking fee kept, as an amount.</param>
/// <param name="NetRefundAmount">The net refund of the line.</param>
/// <param name="ReplacementProductId">The product shipped as a replacement.</param>
/// <param name="SettledAt">When the line was settled.</param>
public sealed record RmaAuthorizationLineDto(
    Guid Id,
    Guid? OriginalOrderLineId,
    Guid? OriginalInvoiceLineId,
    Guid ProductId,
    string Description,
    Guid? SupplierId,
    Guid? LotOrSerialId,
    string? LotNumber,
    string? SerialNumber,
    decimal RequestedQty,
    decimal ApprovedQty,
    decimal ReceivedQty,
    decimal UnitPrice,
    decimal TaxRate,
    string ReturnReasonCode,
    decimal RestockingFeePercent,
    IReadOnlyList<RmaPhoto> PhotoAttachments,
    string? InspectionDisposition,
    Guid? DispositionWarehouseId,
    string? InspectionNotes,
    string? FinancialResolution,
    decimal RestockingFeeAmount,
    decimal NetRefundAmount,
    Guid? ReplacementProductId,
    DateTime? SettledAt)
{
    /// <summary>
    /// Builds the view of a line.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <returns>The view.</returns>
    public static RmaAuthorizationLineDto From(RmaAuthorizationLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new RmaAuthorizationLineDto(
            line.Id,
            line.OriginalOrderLineId,
            line.OriginalInvoiceLineId,
            line.ProductId,
            line.Description,
            line.SupplierId,
            line.LotOrSerialId,
            line.LotNumber,
            line.SerialNumber,
            line.RequestedQty,
            line.ApprovedQty,
            line.ReceivedQty,
            line.UnitPrice,
            line.TaxRate,
            line.ReturnReasonCode,
            line.RestockingFeePercent,
            line.PhotoAttachments is null ? [] : JsonSerializer.Deserialize<List<RmaPhoto>>(line.PhotoAttachments) ?? [],
            line.InspectionDisposition,
            line.DispositionWarehouseId,
            line.InspectionNotes,
            line.FinancialResolution,
            line.RestockingFeeAmount,
            line.NetRefundAmount,
            line.ReplacementProductId,
            line.SettledAt);
    }
}
