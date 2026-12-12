// <copyright file="CrossDockLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// The field rules and the database checks of the cross-dock forms.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="doors">The dock doors.</param>
/// <param name="items">The stock items.</param>
public sealed class CrossDockLookups(IRepository<Warehouse> warehouses, IRepository<DockDoor> doors, IRepository<StockItem> items)
{
    /// <summary>The most lines of an order.</summary>
    public const int MaxLines = 200;

    private const decimal QuantityLimit = 9_999_999_999m;

    /// <summary>Checks the fields shared by creating and changing an order.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The form.</param>
    /// <param name="presence">Whether the references and the lines are required or only when sent.</param>
    public static void Check(ICollection<ValidationFailure> failures, ICrossDockBody body, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "inbound_reference", body.InboundReference, presence, CrossDockOrder.ReferenceMaxLength);
        ContractRules.Text(failures, "outbound_reference", body.OutboundReference, presence, CrossDockOrder.ReferenceMaxLength);
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, CrossDockOrder.NotesMaxLength);
        var lines = body.Lines.Value;
        if (lines is null)
        {
            if (presence == Presence.Required || body.Lines.HasValue)
            {
                ContractRules.Add(failures, "lines", "The lines field is required.");
            }

            return;
        }

        if (lines.Count is 0 or > MaxLines)
        {
            ContractRules.Add(failures, "lines", $"The lines field must have between 1 and {MaxLines.ToString(CultureInfo.InvariantCulture)} items.");
            return;
        }

        for (var index = 0; index < lines.Count; index++)
        {
            var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
            _ = ContractRules.Filled(failures, prefix + "stock_item_id", lines[index].StockItemId, Presence.Required);
            ContractRules.Amount(failures, prefix + "inbound_quantity", lines[index].InboundQuantity, Presence.Required, min: 0m, max: QuantityLimit, minExclusive: true);
            ContractRules.Amount(failures, prefix + "outbound_quantity", lines[index].OutboundQuantity, Presence.Optional, min: 0m, max: QuantityLimit);
        }
    }

    /// <summary>Checks the quantities sent line by line.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="lines">The lines.</param>
    /// <param name="quantityField">The name of the quantity field.</param>
    public static void CheckQuantities(ICollection<ValidationFailure> failures, IReadOnlyList<CrossDockQuantityInput> lines, string quantityField)
    {
        ArgumentNullException.ThrowIfNull(lines);
        for (var index = 0; index < lines.Count; index++)
        {
            var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
            _ = ContractRules.Filled(failures, prefix + "line_id", lines[index].LineId, Presence.Required);
            ContractRules.Amount(failures, prefix + quantityField, lines[index].Quantity, Presence.Required, min: 0m, max: QuantityLimit);
        }
    }

    /// <summary>Checks the warehouse of a new order.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task CheckWarehouseAsync(ICollection<ValidationFailure> failures, Optional<Guid?> warehouseId, CancellationToken cancellationToken)
    {
        if (warehouseId.Value is { } id && !await warehouses.AnyAsync(w => w.Id == id, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "warehouse_id", "The selected warehouse id is invalid.");
        }
    }

    /// <summary>Checks the doors and the stock items of the form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The form.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckReferencesAsync(ICollection<ValidationFailure> failures, ICrossDockBody body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        return CheckReferencesCoreAsync(failures, body, cancellationToken);
    }

    private async Task CheckReferencesCoreAsync(ICollection<ValidationFailure> failures, ICrossDockBody body, CancellationToken cancellationToken)
    {
        await CheckDoorAsync(failures, "inbound_door_id", body.InboundDoorId.Value, cancellationToken).ConfigureAwait(false);
        await CheckDoorAsync(failures, "outbound_door_id", body.OutboundDoorId.Value, cancellationToken).ConfigureAwait(false);
        var lines = body.Lines.Value ?? [];
        for (var index = 0; index < lines.Count; index++)
        {
            if (lines[index].StockItemId.Value is { } id && !await items.AnyAsync(i => i.Id == id, cancellationToken).ConfigureAwait(false))
            {
                var field = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".stock_item_id";
                ContractRules.Add(failures, field, "The selected stock item id is invalid.");
            }
        }
    }

    private async Task CheckDoorAsync(ICollection<ValidationFailure> failures, string field, Guid? doorId, CancellationToken cancellationToken)
    {
        if (doorId is { } id && !await doors.AnyAsync(d => d.Id == id, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
        }
    }
}
