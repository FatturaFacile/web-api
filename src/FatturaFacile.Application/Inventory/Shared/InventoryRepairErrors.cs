// <copyright file="InventoryRepairErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Inventory.Shared;

/// <summary>
/// The refusals of the repair orders. The code of each error is also the suffix of its translation key "problems.{code}".
/// </summary>
public static class InventoryRepairErrors
{
    /// <summary>
    /// The code of the refusal to open a repair of a serial number without customer.
    /// </summary>
    public const string NoCustomer = "inventory_repair_no_customer";

    /// <summary>
    /// The code of the refusal of a status step the repair cannot take.
    /// </summary>
    public const string InvalidTransition = "inventory_repair_invalid_transition";

    /// <summary>
    /// The code of the refusal of a spare part on a repair that takes no more parts.
    /// </summary>
    public const string ClosedForParts = "inventory_repair_closed_for_parts";

    /// <summary>
    /// The code of the refusal of a bin that has no place in a warehouse.
    /// </summary>
    public const string BinWithoutWarehouse = "inventory_bin_without_warehouse";

    /// <summary>
    /// Creates the refusal to open a repair of a serial number that has no customer, when the request names none.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException WithoutCustomer() =>
        new(NoCustomer, "This serial has no customer: name one to open the repair.");

    /// <summary>
    /// Creates the refusal of a status step the repair cannot take.
    /// </summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The requested status.</param>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException TransitionNotAllowed(string from, string to) =>
        new(
            InvalidTransition,
            string.Format(CultureInfo.InvariantCulture, "A repair in status [{0}] cannot become [{1}].", from, to),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = from, ["to"] = to });

    /// <summary>
    /// Creates the refusal of a spare part on a repair that takes no more parts.
    /// </summary>
    /// <param name="status">The status of the repair.</param>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException NoMoreParts(string status) =>
        new(
            ClosedForParts,
            string.Format(CultureInfo.InvariantCulture, "A repair in status [{0}] takes no more parts.", status),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>
    /// Creates the refusal of a bin that has no place in a warehouse.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException BinUnlocated() =>
        new(BinWithoutWarehouse, "source_bin_id", "The source bin has no location in a warehouse.");
}
