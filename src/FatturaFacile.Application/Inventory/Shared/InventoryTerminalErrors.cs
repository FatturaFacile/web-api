// <copyright file="InventoryTerminalErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Inventory.Shared;

/// <summary>
/// The refusals of the handheld barcode terminal. The code of each error is also the suffix of its translation key "problems.{code}".
/// </summary>
public static class InventoryTerminalErrors
{
    /// <summary>
    /// The code of the refusal of a bin code no bin has.
    /// </summary>
    public const string UnknownLocation = "inventory_terminal_unknown_location";

    /// <summary>
    /// The code of the refusal of an item code no item answers.
    /// </summary>
    public const string UnknownItem = "inventory_terminal_unknown_item";

    /// <summary>
    /// The code of the refusal of a lot number the item has not.
    /// </summary>
    public const string UnknownLot = "inventory_terminal_unknown_lot";

    /// <summary>
    /// The code of the refusal of a receipt of a lot-tracked item without lot.
    /// </summary>
    public const string LotRequired = "inventory_terminal_lot_required";

    /// <summary>
    /// The code of the refusal of a serialized item that is not received one unit at a time with its serial number.
    /// </summary>
    public const string SerialOneByOne = "inventory_terminal_serial_one_by_one";

    /// <summary>
    /// The code of the refusal of a pick scanned in another bin than the line's.
    /// </summary>
    public const string WrongBin = "inventory_terminal_wrong_bin";

    /// <summary>
    /// The code of the refusal of a pick scanned for another item than the line's.
    /// </summary>
    public const string WrongItem = "inventory_terminal_wrong_item";

    /// <summary>
    /// The code of the refusal of a pick scanned for another lot than the line's.
    /// </summary>
    public const string WrongLot = "inventory_terminal_wrong_lot";

    /// <summary>
    /// The code of the refusal of a count on a session that takes no more counts.
    /// </summary>
    public const string SessionClosed = "inventory_terminal_session_closed";

    /// <summary>
    /// Creates the refusal of a bin code no bin has.
    /// </summary>
    /// <param name="field">The field that carried the code.</param>
    /// <param name="code">The scanned code.</param>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException Location(string field, string code) =>
        new(UnknownLocation, field, string.Format(CultureInfo.InvariantCulture, "Unknown location [{0}].", code), new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code });

    /// <summary>
    /// Creates the refusal of an item code no item answers.
    /// </summary>
    /// <param name="code">The scanned code.</param>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException Item(string code) =>
        new(UnknownItem, "item_code", string.Format(CultureInfo.InvariantCulture, "Unknown item code [{0}].", code), new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code });

    /// <summary>
    /// Creates the refusal of a lot number the item has not.
    /// </summary>
    /// <param name="number">The lot number.</param>
    /// <param name="sku">The SKU of the item.</param>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException Lot(string number, string sku) =>
        new(UnknownLot, "lot_number", string.Format(CultureInfo.InvariantCulture, "Unknown lot [{0}] for item [{1}].", number, sku), new Dictionary<string, object?>(StringComparer.Ordinal) { ["lot"] = number, ["sku"] = sku });

    /// <summary>
    /// Creates the refusal of a receipt of a lot-tracked item without lot.
    /// </summary>
    /// <param name="sku">The SKU of the item.</param>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException MissingLot(string sku) =>
        new(LotRequired, "lot_number", string.Format(CultureInfo.InvariantCulture, "Item [{0}] is received by lot.", sku), new Dictionary<string, object?>(StringComparer.Ordinal) { ["sku"] = sku });

    /// <summary>
    /// Creates the refusal of a serialized item received in bulk or without its serial number.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException SerialByOne() =>
        new(SerialOneByOne, "serial_number", "A serialized item is received one unit at a time, with its serial number.");

    /// <summary>
    /// Creates the refusal of a pick scanned in the wrong bin.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException PickBin() =>
        new(WrongBin, "bin_code", "Wrong bin: this line is picked from another location.");

    /// <summary>
    /// Creates the refusal of a pick scanned for the wrong item.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException PickItem() =>
        new(WrongItem, "item_code", "Wrong item: this line picks another product.");

    /// <summary>
    /// Creates the refusal of a pick scanned for the wrong lot.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException PickLot() =>
        new(WrongLot, "lot_number", "Wrong lot: this line picks another lot.");

    /// <summary>
    /// Creates the refusal of a count on a session that takes no more counts.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException ClosedSession() =>
        new(SessionClosed, "session_id", "This count session is closed.");
}
