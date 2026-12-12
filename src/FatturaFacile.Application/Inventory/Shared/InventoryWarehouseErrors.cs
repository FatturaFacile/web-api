// <copyright file="InventoryWarehouseErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Inventory.Shared;

/// <summary>
/// The refusals of the warehouse master data. The code of each error is also the suffix of its translation key "problems.{code}".
/// </summary>
public static class InventoryWarehouseErrors
{
    /// <summary>
    /// The code of the refusal to delete the primary warehouse.
    /// </summary>
    public const string PrimaryProtected = "inventory_warehouse_primary";

    /// <summary>
    /// The code of the refusal to delete a warehouse that still holds stock.
    /// </summary>
    public const string HoldsStock = "inventory_warehouse_holds_stock";

    /// <summary>
    /// The code of the refusal to add a bin whose code the rack already uses.
    /// </summary>
    public const string BinCodeUsed = "inventory_bin_code_taken";

    /// <summary>
    /// The validation message of a code that another warehouse already uses.
    /// </summary>
    public const string CodeTakenMessage = "The code has already been taken.";

    /// <summary>
    /// Creates the refusal to delete the primary warehouse.
    /// </summary>
    /// <param name="name">The name of the warehouse.</param>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException Primary(string name) => new(
        PrimaryProtected,
        string.Format(CultureInfo.InvariantCulture, "The warehouse [{0}] is the primary warehouse and cannot be deleted.", name),
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["warehouse"] = name });

    /// <summary>
    /// Creates the refusal to delete a warehouse that still holds stock.
    /// </summary>
    /// <param name="name">The name of the warehouse.</param>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException Stock(string name) => new(
        HoldsStock,
        string.Format(CultureInfo.InvariantCulture, "The warehouse [{0}] still holds stock and cannot be deleted.", name),
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["warehouse"] = name });

    /// <summary>
    /// Creates the refusal to add a bin whose code the rack already uses.
    /// </summary>
    /// <param name="code">The bin code.</param>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException BinCodeTaken(string code) => new(
        BinCodeUsed,
        string.Format(CultureInfo.InvariantCulture, "The rack already has a bin with the code [{0}].", code),
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code });
}
