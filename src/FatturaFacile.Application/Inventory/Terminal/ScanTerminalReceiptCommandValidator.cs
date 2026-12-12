// <copyright file="ScanTerminalReceiptCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Terminal;

/// <summary>
/// Validates <see cref="ScanTerminalReceiptCommand"/>.
/// </summary>
public sealed class ScanTerminalReceiptCommandValidator : AbstractValidator<ScanTerminalReceiptCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ScanTerminalReceiptCommandValidator"/> class.
    /// </summary>
    /// <param name="receipts">The purchase receipts.</param>
    public ScanTerminalReceiptCommandValidator(IRepository<PurchaseReceipt> receipts)
    {
        this.Required(c => c.DeviceId.Value, "device_id");
        this.MaxLength(c => c.DeviceId.Value, "device_id", StockTerminalScan.IdMaxLength);
        this.Required(c => c.ClientScanId.Value, "client_scan_id");
        this.MaxLength(c => c.ClientScanId.Value, "client_scan_id", StockTerminalScan.IdMaxLength);
        this.Required(c => c.ItemCode.Value, "item_code");
        this.MaxLength(c => c.ItemCode.Value, "item_code", TerminalLimits.ItemCodeMaxLength);
        this.Required(c => c.BinCode.Value, "bin_code");
        this.MaxLength(c => c.BinCode.Value, "bin_code", TerminalLimits.BinCodeMaxLength);
        this.Required(c => c.Quantity.Value, "quantity");
        this.Between(c => c.Quantity.Value, "quantity", min: 0m, max: null, exclusiveMin: true);
        this.MaxLength(c => c.LotNumber.Value, "lot_number", TerminalLimits.LotNumberMaxLength);
        this.MaxLength(c => c.SerialNumber.Value, "serial_number", TerminalLimits.SerialNumberMaxLength);
        this.Exists(c => c.PurchaseReceiptId.Value, "purchase_receipt_id", receipts);
    }
}
