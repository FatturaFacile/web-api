// <copyright file="CustomerReturnLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// A line of a customer return.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="InvoiceItemId">The invoice line.</param>
/// <param name="DeliveryNoteItemId">The delivery note line.</param>
/// <param name="SalesOrderItemId">The sales order line.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity asked to return.</param>
/// <param name="QuantityReceived">The quantity that arrived.</param>
/// <param name="QuantityInspected">The quantity that was inspected.</param>
/// <param name="UnitPrice">The unit price of the sale, after discount.</param>
/// <param name="TaxRate">The VAT rate of the sale.</param>
/// <param name="SerialNumber">The serial number.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="ReasonCode">The reason code of the line.</param>
/// <param name="Grade">The grade given at the inspection.</param>
/// <param name="Disposition">What is done with the goods.</param>
/// <param name="PhotoUrls">The addresses of the photos.</param>
/// <param name="InspectionNotes">The notes of the inspection.</param>
/// <param name="StockMovementId">The stock movement of the receipt.</param>
public sealed record CustomerReturnLineDto(
    Guid Id,
    Guid? InvoiceItemId,
    Guid? DeliveryNoteItemId,
    Guid? SalesOrderItemId,
    Guid ProductId,
    string Description,
    decimal Quantity,
    decimal QuantityReceived,
    decimal QuantityInspected,
    decimal UnitPrice,
    decimal TaxRate,
    string? SerialNumber,
    string? LotNumber,
    string? ReasonCode,
    string? Grade,
    string? Disposition,
    IReadOnlyList<string> PhotoUrls,
    string? InspectionNotes,
    Guid? StockMovementId)
{
    /// <summary>
    /// Builds the view of a line.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <returns>The view.</returns>
    public static CustomerReturnLineDto From(CustomerReturnLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new CustomerReturnLineDto(
            line.Id,
            line.InvoiceItemId,
            line.DeliveryNoteItemId,
            line.SalesOrderItemId,
            line.ProductId,
            line.Description,
            line.Quantity,
            line.QuantityReceived,
            line.QuantityInspected,
            line.UnitPrice,
            line.TaxRate,
            line.SerialNumber,
            line.LotNumber,
            line.ReasonCode,
            line.Grade,
            line.Disposition,
            line.PhotoUrls,
            line.InspectionNotes,
            line.StockMovementId);
    }
}
