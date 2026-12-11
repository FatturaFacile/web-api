// <copyright file="StockLotSerialDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// A serial number of a lot.
/// </summary>
/// <param name="Id">The serial number record.</param>
/// <param name="SerialNumber">The serial number.</param>
/// <param name="Status">The status ("in_stock", ...).</param>
/// <param name="ComplianceStatus">The compliance status ("released" when it was never restricted).</param>
/// <param name="WarrantyStartDate">The start of the warranty.</param>
/// <param name="WarrantyEndDate">The end of the warranty.</param>
public sealed record StockLotSerialDto(
    Guid Id,
    string SerialNumber,
    string Status,
    string ComplianceStatus,
    DateOnly? WarrantyStartDate,
    DateOnly? WarrantyEndDate)
{
    /// <summary>
    /// Builds the DTO of a serial number.
    /// </summary>
    /// <param name="serial">The serial number.</param>
    /// <returns>The DTO.</returns>
    public static StockLotSerialDto From(StockSerialNumber serial)
    {
        ArgumentNullException.ThrowIfNull(serial);
        return new StockLotSerialDto(
            serial.Id,
            serial.SerialNumber,
            serial.Status,
            string.IsNullOrEmpty(serial.ComplianceStatus) ? StockLot.ComplianceReleased : serial.ComplianceStatus,
            serial.WarrantyStartDate,
            serial.WarrantyEndDate);
    }
}
