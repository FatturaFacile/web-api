// <copyright file="RmaLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// A line of a return authorisation (Laravel "RmaResource" lines).
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="InvoiceItemId">The invoice line.</param>
/// <param name="SalesOrderItemId">The sales order line.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity asked to return.</param>
/// <param name="QuantityReceived">The quantity that arrived.</param>
/// <param name="QuantityInspected">The quantity that was inspected.</param>
/// <param name="UnitPrice">The unit price of the sale, after discount.</param>
/// <param name="SerialNumber">The serial number.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="ReasonCode">The reason code of the line.</param>
/// <param name="Disposition">What is done with the goods.</param>
/// <param name="DispositionWarehouseId">The warehouse the goods were put in.</param>
/// <param name="SupplierId">The supplier the goods go back to.</param>
/// <param name="InspectionNotes">The notes of the inspection.</param>
/// <param name="StockMovementId">The stock movement of the goods.</param>
public sealed record RmaLineDto(
    Guid Id,
    Guid? InvoiceItemId,
    Guid? SalesOrderItemId,
    Guid ProductId,
    string Description,
    decimal Quantity,
    decimal QuantityReceived,
    decimal QuantityInspected,
    decimal UnitPrice,
    string? SerialNumber,
    string? LotNumber,
    string? ReasonCode,
    string? Disposition,
    Guid? DispositionWarehouseId,
    Guid? SupplierId,
    string? InspectionNotes,
    Guid? StockMovementId)
{
    /// <summary>
    /// Builds the view of a line.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <returns>The view.</returns>
    public static RmaLineDto From(RmaLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new RmaLineDto(
            line.Id,
            line.InvoiceItemId,
            line.SalesOrderItemId,
            line.ProductId,
            line.Description,
            line.Quantity,
            line.QuantityReceived,
            line.QuantityInspected,
            line.UnitPrice,
            line.SerialNumber,
            line.LotNumber,
            line.ReasonCode,
            line.Disposition,
            line.DispositionWarehouseId,
            line.SupplierId,
            line.InspectionNotes,
            line.StockMovementId);
    }
}
