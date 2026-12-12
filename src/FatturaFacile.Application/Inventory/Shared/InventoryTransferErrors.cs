// <copyright file="InventoryTransferErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Inventory.Shared;

/// <summary>
/// The refusals of the transfer orders. The code of each error is also the suffix of its translation key "problems.{code}".
/// </summary>
public static class InventoryTransferErrors
{
    /// <summary>
    /// The code of the refusal of an operation the status of the order does not allow.
    /// </summary>
    public const string WrongStatus = "inventory_transfer_wrong_status";

    /// <summary>
    /// The code of the refusal of a shipment that the source warehouse cannot cover.
    /// </summary>
    public const string InsufficientStock = "inventory_transfer_insufficient_stock";

    /// <summary>
    /// The code of the refusal of a receipt that names a line of another order.
    /// </summary>
    public const string ForeignLine = "inventory_transfer_foreign_line";

    /// <summary>
    /// The code of the refusal of a receipt that accounts for more units than are in transit.
    /// </summary>
    public const string ReceiptTooLarge = "inventory_transfer_receipt_too_large";

    /// <summary>
    /// The code of the refusal of a destination bin that cannot take the goods.
    /// </summary>
    public const string WrongDestinationBin = "inventory_transfer_wrong_destination_bin";

    /// <summary>
    /// The code of the refusal of a discrepancy that is already resolved.
    /// </summary>
    public const string DiscrepancyAlreadyResolved = "inventory_transfer_discrepancy_resolved";

    /// <summary>
    /// Creates the refusal of an operation the status of the order does not allow.
    /// </summary>
    /// <param name="current">The status of the order.</param>
    /// <param name="needed">The statuses the operation needs.</param>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException Status(string current, IReadOnlyCollection<string> needed)
    {
        ArgumentNullException.ThrowIfNull(needed);
        var joined = string.Join(" or ", needed);
        return new(
            WrongStatus,
            string.Format(CultureInfo.InvariantCulture, "The transfer order is {0}: the operation needs status {1}.", current, joined),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = current, ["needed"] = joined });
    }

    /// <summary>
    /// Creates the refusal of a shipment that the source warehouse cannot cover.
    /// </summary>
    /// <param name="sku">The SKU of the item.</param>
    /// <param name="warehouse">The name of the source warehouse.</param>
    /// <param name="required">The quantity that was asked.</param>
    /// <param name="available">The quantity the warehouse can give.</param>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException NotEnoughStock(string sku, string warehouse, decimal required, decimal available) =>
        new(
            InsufficientStock,
            string.Format(CultureInfo.InvariantCulture, "Warehouse [{0}] cannot cover {1:0.0000} of item [{2}]: {3:0.0000} available.", warehouse, required, sku, available),
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["sku"] = sku,
                ["warehouse"] = warehouse,
                ["required"] = required.ToString("0.0000", CultureInfo.InvariantCulture),
                ["available"] = available.ToString("0.0000", CultureInfo.InvariantCulture),
            });

    /// <summary>
    /// Creates the refusal of a receipt that names a line of another order.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException Foreign() =>
        new(ForeignLine, "lines", "Every receipt must name a line of this transfer order.");

    /// <summary>
    /// Creates the refusal of a receipt that accounts for more units than are in transit.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <param name="outstanding">The units in transit.</param>
    /// <param name="received">The units received in good condition.</param>
    /// <param name="damaged">The units that arrived damaged.</param>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException TooLarge(Guid line, decimal outstanding, decimal received, decimal damaged) =>
        new(
            ReceiptTooLarge,
            "lines",
            string.Format(CultureInfo.InvariantCulture, "Line {0} has {1:0.0000} units in transit: {2:0.0000} received and {3:0.0000} damaged cannot be accounted for.", line, outstanding, received, damaged),
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["line"] = line,
                ["outstanding"] = outstanding.ToString("0.0000", CultureInfo.InvariantCulture),
                ["received"] = received.ToString("0.0000", CultureInfo.InvariantCulture),
                ["damaged"] = damaged.ToString("0.0000", CultureInfo.InvariantCulture),
            });

    /// <summary>
    /// Creates the refusal of a destination bin that cannot take the goods.
    /// </summary>
    /// <param name="barcode">The barcode of the bin.</param>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException DestinationBin(string barcode) =>
        new(
            WrongDestinationBin,
            "lines",
            string.Format(CultureInfo.InvariantCulture, "Bin [{0}] is not a bin of the destination warehouse that can receive stock.", barcode),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["bin"] = barcode });

    /// <summary>
    /// Creates the refusal of a discrepancy that a manager has already resolved.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException DiscrepancyResolved() =>
        new(DiscrepancyAlreadyResolved, "This discrepancy has already been resolved.", new Dictionary<string, object?>(StringComparer.Ordinal));
}
