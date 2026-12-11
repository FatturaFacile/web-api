// <copyright file="CreateGoodsReceiptCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// Validates <see cref="CreateGoodsReceiptCommand"/> (Laravel "SaveGoodsReceiptRequest").
/// </summary>
public sealed class CreateGoodsReceiptCommandValidator : AbstractValidator<CreateGoodsReceiptCommand>
{
    private readonly IRepository<PurchaseOrder> _orders;
    private readonly IRepository<Warehouse> _warehouses;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateGoodsReceiptCommandValidator"/> class.
    /// </summary>
    /// <param name="orders">The purchase orders.</param>
    /// <param name="warehouses">The warehouses.</param>
    public CreateGoodsReceiptCommandValidator(IRepository<PurchaseOrder> orders, IRepository<Warehouse> warehouses)
    {
        _orders = orders;
        _warehouses = warehouses;
        _ = RuleFor(c => c).CustomAsync(async (command, context, cancellationToken) =>
        {
            var failures = new List<ValidationFailure>();
            await CheckAsync(failures, command, cancellationToken).ConfigureAwait(false);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static void CheckHeader(List<ValidationFailure> failures, CreateGoodsReceiptCommand command)
    {
        ContractRules.Text(failures, "supplier_ddt_number", command.SupplierDdtNumber, Presence.Required, GoodsReceivingReceipt.DdtNumberMaxLength);
        _ = ContractRules.Filled(failures, "physical_arrival_date", command.PhysicalArrivalDate, Presence.Required);
        ContractRules.Text(failures, "carrier_name", command.CarrierName, Presence.Optional, GoodsReceivingReceipt.CarrierMaxLength);
        ContractRules.Text(failures, "tracking_number", command.TrackingNumber, Presence.Optional, GoodsReceivingReceipt.TrackingMaxLength);
        ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, GoodsReceivingReceipt.NotesMaxLength);
        if (ContractRules.Filled(failures, "package_count", command.PackageCount, Presence.Required))
        {
            var count = command.PackageCount.Value!.Value;
            if (count is < 0 or > GoodsReceivingReceipt.PackageCountMax)
            {
                ContractRules.Add(failures, "package_count", $"The package count field must be between 0 and {GoodsReceivingReceipt.PackageCountMax.ToString(CultureInfo.InvariantCulture)}.");
            }
        }

        var known = failures.Count;
        ContractRules.OneOf(failures, "package_condition", command.PackageCondition, Presence.Required, PackageConditions.All);
        var damaged = failures.Count == known && !string.Equals(command.PackageCondition.Value, PackageConditions.Intact, StringComparison.Ordinal);
        if (damaged && string.IsNullOrWhiteSpace(command.PackageConditionNotes.Value))
        {
            ContractRules.Add(failures, "package_condition_notes", "The package condition notes field is required when package condition is not intact.");
        }
        else
        {
            ContractRules.Text(failures, "package_condition_notes", command.PackageConditionNotes, Presence.Optional, GoodsReceivingReceipt.NotesMaxLength);
        }
    }

    private static void CheckTracking(List<ValidationFailure> failures, GoodsReceiptTrackingInput entry, string prefix)
    {
        ContractRules.Text(failures, prefix + "lot_number", entry.LotNumber, Presence.Optional, GoodsReceivingTracking.LotMaxLength);
        ContractRules.Text(failures, prefix + "serial_number", entry.SerialNumber, Presence.Optional, GoodsReceivingTracking.SerialMaxLength);
        ContractRules.Amount(failures, prefix + "quantity", entry.Quantity, Presence.Required, 0m, CreateGoodsReceiptCommand.MaxQuantity, minExclusive: true);
    }

    private static void CheckLine(List<ValidationFailure> failures, GoodsReceiptLineInput line, string prefix)
    {
        _ = ContractRules.Filled(failures, prefix + "purchase_order_line_id", line.PurchaseOrderLineId, Presence.Required);
        ContractRules.Amount(failures, prefix + "received_quantity", line.ReceivedQuantity, Presence.Required, 0m, CreateGoodsReceiptCommand.MaxQuantity, minExclusive: true);
        ContractRules.Amount(failures, prefix + "rejected_quantity", line.RejectedQuantity, Presence.Optional, 0m, CreateGoodsReceiptCommand.MaxQuantity);
        ContractRules.Text(failures, prefix + "notes", line.Notes, Presence.Optional, GoodsReceivingLine.NotesMaxLength);
        var entries = line.Tracking.Value;
        if (entries is null)
        {
            return;
        }

        if (entries.Count > CreateGoodsReceiptCommand.MaxTracking)
        {
            ContractRules.Add(failures, prefix + "tracking", $"The tracking field must not have more than {CreateGoodsReceiptCommand.MaxTracking.ToString(CultureInfo.InvariantCulture)} items.");
        }

        for (var index = 0; index < entries.Count; index++)
        {
            CheckTracking(failures, entries[index], prefix + "tracking." + index.ToString(CultureInfo.InvariantCulture) + ".");
        }
    }

    private static void CheckLines(List<ValidationFailure> failures, CreateGoodsReceiptCommand command)
    {
        var lines = command.Lines.Value;
        if (lines is null)
        {
            ContractRules.Add(failures, "lines", "The lines field is required.");
            return;
        }

        if (lines.Count == 0)
        {
            ContractRules.Add(failures, "lines", "The lines field must have at least 1 items.");
            return;
        }

        if (lines.Count > CreateGoodsReceiptCommand.MaxLines)
        {
            ContractRules.Add(failures, "lines", $"The lines field must not have more than {CreateGoodsReceiptCommand.MaxLines.ToString(CultureInfo.InvariantCulture)} items.");
            return;
        }

        for (var index = 0; index < lines.Count; index++)
        {
            CheckLine(failures, lines[index], "lines." + index.ToString(CultureInfo.InvariantCulture) + ".");
        }
    }

    private async Task CheckAsync(List<ValidationFailure> failures, CreateGoodsReceiptCommand command, CancellationToken cancellationToken)
    {
        if (ContractRules.Filled(failures, "purchase_order_id", command.PurchaseOrderId, Presence.Required))
        {
            var orderId = command.PurchaseOrderId.Value!.Value;
            if (!await _orders.AnyAsync(o => o.Id == orderId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "purchase_order_id", "The selected purchase order id is invalid.");
            }
        }

        if (ContractRules.Filled(failures, "warehouse_id", command.WarehouseId, Presence.Required))
        {
            var warehouseId = command.WarehouseId.Value!.Value;
            if (!await _warehouses.AnyAsync(w => w.Id == warehouseId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "warehouse_id", "The selected warehouse id is invalid.");
            }
        }

        CheckHeader(failures, command);
        CheckLines(failures, command);
    }
}
