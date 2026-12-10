// <copyright file="InventoryErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Inventory.Shared;

/// <summary>
/// The refusals of the inventory module. The code of each error is also the suffix of its translation key
/// "problems.{code}".
/// </summary>
public static class InventoryErrors
{
    /// <summary>
    /// The code of the refusal of a user that is not an inventory manager.
    /// </summary>
    public const string ManagerRequired = "inventory_manager_required";

    /// <summary>
    /// The code of the refusal of an adjustment decision.
    /// </summary>
    public const string AdjustmentDecisionDenied = "inventory_adjustment_decision_denied";

    /// <summary>
    /// The code of the refusal of a movement that needs more stock than is available.
    /// </summary>
    public const string InsufficientStock = "insufficient_stock";

    /// <summary>
    /// The code of the refusal of an adjustment line whose bin is not in the warehouse of the adjustment.
    /// </summary>
    public const string BinsOutsideWarehouse = "bins_outside_warehouse";

    /// <summary>
    /// The code of the refusal of ABC shares that do not satisfy 0 &lt; A &lt; B &lt;= 100.
    /// </summary>
    public const string InvalidAbcShares = "invalid_abc_shares";

    /// <summary>
    /// Creates the refusal of a user that is not an inventory manager (owner or admin of the tenant).
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException NotManager() =>
        new(ManagerRequired, "This action needs the owner or admin role of the tenant.");

    /// <summary>
    /// Creates the refusal of an approval or a rejection the user is not allowed to take: the adjustment is not waiting for
    /// approval, the user is not a manager, or the user created the adjustment (segregation of duties).
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException AdjustmentDecisionNotAllowed() =>
        new(AdjustmentDecisionDenied, "This action is unauthorized.");

    /// <summary>
    /// Creates the refusal of a movement that needs more stock than a bin has available.
    /// </summary>
    /// <param name="binBarcode">The barcode of the bin.</param>
    /// <param name="required">The quantity needed.</param>
    /// <param name="available">The quantity available.</param>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException NotEnoughStock(string binBarcode, decimal required, decimal available) =>
        new(
            InsufficientStock,
            "lines",
            string.Format(CultureInfo.InvariantCulture, "Insufficient available stock in bin [{0}]. Required: {1:0.0000}, Available: {2:0.0000}.", binBarcode, required, available),
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["bin"] = binBarcode,
                ["required"] = required.ToString("0.0000", CultureInfo.InvariantCulture),
                ["available"] = available.ToString("0.0000", CultureInfo.InvariantCulture),
            });

    /// <summary>
    /// Creates the refusal of adjustment lines that name a bin outside the warehouse of the adjustment.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException BinOutsideWarehouse() =>
        new(BinsOutsideWarehouse, "lines", "Every adjustment line must name a bin of the adjustment warehouse.");

    /// <summary>
    /// Creates the refusal of ABC shares that do not satisfy 0 &lt; A &lt; B &lt;= 100.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException AbcSharesInvalid() =>
        new(InvalidAbcShares, "a_share", "The ABC shares must satisfy 0 < A share < B share <= 100.");
}
