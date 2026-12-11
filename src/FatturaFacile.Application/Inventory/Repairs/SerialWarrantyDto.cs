// <copyright file="SerialWarrantyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// The warranty of a serial number (the legacy "RepairOrderController::warrantyOf" array).
/// </summary>
/// <param name="StockSerialNumberId">The serial number.</param>
/// <param name="SerialNumber">The serial number text.</param>
/// <param name="StockItemId">The item.</param>
/// <param name="ItemName">The name of the item.</param>
/// <param name="ContactId">The customer the serial number was sold to.</param>
/// <param name="PurchaseDate">The purchase date.</param>
/// <param name="PurchaseValue">The purchase value.</param>
/// <param name="PurchaseCurrency">The currency of the purchase value.</param>
/// <param name="WarrantyStartDate">The start of the warranty.</param>
/// <param name="WarrantyEndDate">The end of the warranty.</param>
/// <param name="WarrantyTerms">The warranty terms.</param>
/// <param name="Warranty">The warranty status today.</param>
/// <param name="OpenRepairs">The repairs of the serial number that are not over.</param>
public sealed record SerialWarrantyDto(
    Guid StockSerialNumberId,
    string SerialNumber,
    Guid StockItemId,
    string? ItemName,
    Guid? ContactId,
    DateOnly? PurchaseDate,
    decimal? PurchaseValue,
    string? PurchaseCurrency,
    DateOnly? WarrantyStartDate,
    DateOnly? WarrantyEndDate,
    string? WarrantyTerms,
    WarrantyStatusDto Warranty,
    int OpenRepairs)
{
    /// <summary>
    /// Maps a serial number.
    /// </summary>
    /// <param name="serial">The serial number.</param>
    /// <param name="itemName">The name of the item.</param>
    /// <param name="warranty">The warranty status.</param>
    /// <param name="openRepairs">The repairs that are not over.</param>
    /// <returns>The DTO.</returns>
    public static SerialWarrantyDto From(StockSerialNumber serial, string? itemName, WarrantyStatusDto warranty, int openRepairs)
    {
        ArgumentNullException.ThrowIfNull(serial);
        ArgumentNullException.ThrowIfNull(warranty);
        return new SerialWarrantyDto(
            serial.Id,
            serial.SerialNumber,
            serial.StockItemId,
            itemName,
            serial.ContactId,
            serial.PurchaseDate,
            serial.PurchaseValue,
            serial.PurchaseCurrency,
            serial.WarrantyStartDate,
            serial.WarrantyEndDate,
            serial.WarrantyTerms,
            warranty,
            openRepairs);
    }
}
