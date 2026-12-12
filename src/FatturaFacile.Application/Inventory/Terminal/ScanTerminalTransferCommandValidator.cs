// <copyright file="ScanTerminalTransferCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Terminal;

/// <summary>
/// Validates <see cref="ScanTerminalTransferCommand"/>.
/// </summary>
public sealed class ScanTerminalTransferCommandValidator : AbstractValidator<ScanTerminalTransferCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ScanTerminalTransferCommandValidator"/> class.
    /// </summary>
    public ScanTerminalTransferCommandValidator()
    {
        this.Required(c => c.DeviceId.Value, "device_id");
        this.MaxLength(c => c.DeviceId.Value, "device_id", StockTerminalScan.IdMaxLength);
        this.Required(c => c.ClientScanId.Value, "client_scan_id");
        this.MaxLength(c => c.ClientScanId.Value, "client_scan_id", StockTerminalScan.IdMaxLength);
        this.Required(c => c.ItemCode.Value, "item_code");
        this.MaxLength(c => c.ItemCode.Value, "item_code", TerminalLimits.ItemCodeMaxLength);
        this.Required(c => c.FromBinCode.Value, "from_bin_code");
        this.MaxLength(c => c.FromBinCode.Value, "from_bin_code", TerminalLimits.BinCodeMaxLength);
        this.Required(c => c.ToBinCode.Value, "to_bin_code");
        this.MaxLength(c => c.ToBinCode.Value, "to_bin_code", TerminalLimits.BinCodeMaxLength);
        this.Required(c => c.Quantity.Value, "quantity");
        this.Between(c => c.Quantity.Value, "quantity", min: 0m, max: null, exclusiveMin: true);
        this.MaxLength(c => c.LotNumber.Value, "lot_number", TerminalLimits.LotNumberMaxLength);
    }
}
