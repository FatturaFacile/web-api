// <copyright file="ScanTerminalCountCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Terminal;

/// <summary>
/// Validates <see cref="ScanTerminalCountCommand"/>.
/// </summary>
public sealed class ScanTerminalCountCommandValidator : AbstractValidator<ScanTerminalCountCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ScanTerminalCountCommandValidator"/> class.
    /// </summary>
    /// <param name="sessions">The count sessions.</param>
    public ScanTerminalCountCommandValidator(IRepository<InventoryCountSession> sessions)
    {
        this.Required(c => c.DeviceId.Value, "device_id");
        this.MaxLength(c => c.DeviceId.Value, "device_id", StockTerminalScan.IdMaxLength);
        this.Required(c => c.ClientScanId.Value, "client_scan_id");
        this.MaxLength(c => c.ClientScanId.Value, "client_scan_id", StockTerminalScan.IdMaxLength);
        this.Required(c => c.SessionId.Value, "session_id");
        this.Exists(c => c.SessionId.Value, "session_id", sessions);
        this.Required(c => c.ItemCode.Value, "item_code");
        this.MaxLength(c => c.ItemCode.Value, "item_code", TerminalLimits.ItemCodeMaxLength);
        this.Required(c => c.BinCode.Value, "bin_code");
        this.MaxLength(c => c.BinCode.Value, "bin_code", TerminalLimits.BinCodeMaxLength);
        this.Required(c => c.Quantity.Value, "quantity");
        this.Between(c => c.Quantity.Value, "quantity", min: 0m, max: null);
        this.MaxLength(c => c.LotNumber.Value, "lot_number", TerminalLimits.LotNumberMaxLength);
    }
}
