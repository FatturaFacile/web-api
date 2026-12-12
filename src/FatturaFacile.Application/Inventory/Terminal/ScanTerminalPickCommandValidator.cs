// <copyright file="ScanTerminalPickCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Terminal;

/// <summary>
/// Validates <see cref="ScanTerminalPickCommand"/>.
/// </summary>
public sealed class ScanTerminalPickCommandValidator : AbstractValidator<ScanTerminalPickCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ScanTerminalPickCommandValidator"/> class.
    /// </summary>
    /// <param name="pickLines">The pick lines.</param>
    public ScanTerminalPickCommandValidator(IRepository<StockPickLine> pickLines)
    {
        this.Required(c => c.DeviceId.Value, "device_id");
        this.MaxLength(c => c.DeviceId.Value, "device_id", StockTerminalScan.IdMaxLength);
        this.Required(c => c.ClientScanId.Value, "client_scan_id");
        this.MaxLength(c => c.ClientScanId.Value, "client_scan_id", StockTerminalScan.IdMaxLength);
        this.Required(c => c.PickLineId.Value, "pick_line_id");
        this.Exists(c => c.PickLineId.Value, "pick_line_id", pickLines);
        this.Required(c => c.ItemCode.Value, "item_code");
        this.MaxLength(c => c.ItemCode.Value, "item_code", TerminalLimits.ItemCodeMaxLength);
        this.Required(c => c.BinCode.Value, "bin_code");
        this.MaxLength(c => c.BinCode.Value, "bin_code", TerminalLimits.BinCodeMaxLength);
        this.Required(c => c.Quantity.Value, "quantity");
        this.Between(c => c.Quantity.Value, "quantity", min: 0m, max: null);
        this.MaxLength(c => c.LotNumber.Value, "lot_number", TerminalLimits.LotNumberMaxLength);
        this.MaxLength(c => c.DestinationBinCode.Value, "destination_bin_code", TerminalLimits.BinCodeMaxLength);
    }
}
