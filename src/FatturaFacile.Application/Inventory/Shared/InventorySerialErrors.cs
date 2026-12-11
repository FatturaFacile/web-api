// <copyright file="InventorySerialErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Inventory.Shared;

/// <summary>
/// The refusals of the serial numbers. The code of each error is also the suffix of its translation key "problems.{code}".
/// </summary>
public static class InventorySerialErrors
{
    /// <summary>
    /// The code of the refusal of a serial number text the item already uses.
    /// </summary>
    public const string SerialNumberInUse = "inventory_serial_number_taken";

    /// <summary>
    /// The code of the refusal of a user that may not block, quarantine or release serial numbers.
    /// </summary>
    public const string SerialBlockDenied = "inventory_serial_block_denied";

    /// <summary>
    /// The code of the refusal of a warranty that ends before it starts.
    /// </summary>
    public const string WarrantyEndsBeforeStart = "inventory_serial_warranty_ends_before_start";

    /// <summary>
    /// The permission that lets a user block, quarantine and release serial numbers.
    /// </summary>
    public const string BlockPermission = "inventory.serials.block";

    /// <summary>
    /// Creates the refusal of a serial number text the item already uses.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException SerialTaken() =>
        new(SerialNumberInUse, "serial_number", "The serial number has already been taken for this item.");

    /// <summary>
    /// Creates the refusal of a user that may not block, quarantine or release serial numbers.
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException BlockNotAllowed() =>
        new(SerialBlockDenied, "Forbidden");

    /// <summary>
    /// Creates the refusal of a warranty that ends before it starts.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException WarrantyBeforeStart() =>
        new(WarrantyEndsBeforeStart, "warranty_end_date", "The warranty end date field must be a date after or equal to warranty start date.");
}
