// <copyright file="InventoryLandedCostErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Inventory.Shared;

/// <summary>
/// The refusals of the landed cost documents. The code of each error is also the suffix of its translation key "problems.{code}".
/// </summary>
public static class InventoryLandedCostErrors
{
    /// <summary>
    /// The code of the refusal to apply a document that is not a draft.
    /// </summary>
    public const string NotDraft = "inventory_landed_cost_not_draft";

    /// <summary>
    /// The code of the refusal to reverse a document that is not an applied original.
    /// </summary>
    public const string NotReversible = "inventory_landed_cost_not_reversible";

    /// <summary>
    /// The code of the refusal of receipts without cost layers.
    /// </summary>
    public const string ReceiptsWithoutLayers = "inventory_landed_cost_receipts_without_layers";

    /// <summary>
    /// The code of the refusal of purchase orders without receipts.
    /// </summary>
    public const string OrdersWithoutReceipts = "inventory_landed_cost_orders_without_receipts";

    /// <summary>
    /// The code of the refusal of an allocation key an item has no physical value for.
    /// </summary>
    public const string MissingPhysicalBasis = "inventory_landed_cost_missing_basis";

    /// <summary>
    /// The code of the refusal of an allocation without any basis.
    /// </summary>
    public const string NoBasis = "inventory_landed_cost_no_basis";

    /// <summary>
    /// The code of the refusal of a date inside a closed inventory period.
    /// </summary>
    public const string PeriodClosed = "inventory_landed_cost_period_closed";

    /// <summary>
    /// The code of the refusal of a user without the valuation permission.
    /// </summary>
    public const string PermissionDenied = "inventory_valuation_manage_denied";

    /// <summary>
    /// Creates the refusal to apply a document that is not a draft.
    /// </summary>
    /// <param name="number">The document number.</param>
    /// <param name="status">The status of the document.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException DocumentNotDraft(string number, string status) =>
        new(
            NotDraft,
            string.Format(CultureInfo.InvariantCulture, "Landed cost document [{0}] is {1}; only draft documents can be applied.", number, status),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number, ["status"] = status });

    /// <summary>
    /// Creates the refusal to reverse a document that is not an applied original.
    /// </summary>
    /// <param name="number">The document number.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException DocumentNotReversible(string number) =>
        new(
            NotReversible,
            string.Format(CultureInfo.InvariantCulture, "Landed cost document [{0}] cannot be reversed: only applied, non-reversal documents can be reversed.", number),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number });

    /// <summary>
    /// Creates the refusal of receipts that have no cost layers to allocate to.
    /// </summary>
    /// <param name="receiptIds">The receipts.</param>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException NoLayers(IEnumerable<Guid> receiptIds) =>
        new(
            ReceiptsWithoutLayers,
            "receipt_ids",
            "The following goods receipts have no inventory receipt layers to allocate to: " + string.Join(", ", receiptIds) + ".",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["receipts"] = string.Join(", ", receiptIds) });

    /// <summary>
    /// Creates the refusal of purchase orders that have nothing received with cost layers.
    /// </summary>
    /// <param name="orderIds">The purchase orders.</param>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException NoReceiptsForOrders(IEnumerable<Guid> orderIds) =>
        new(
            OrdersWithoutReceipts,
            "purchase_order_ids",
            "The following purchase orders have no goods receipts with inventory layers to allocate to: " + string.Join(", ", orderIds) + ".",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["orders"] = string.Join(", ", orderIds) });

    /// <summary>
    /// Creates the refusal of an allocation by weight or volume of items that have none.
    /// </summary>
    /// <param name="key">The allocation key.</param>
    /// <param name="skus">The items without the value.</param>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException MissingBasis(string key, IEnumerable<string> skus) =>
        new(
            MissingPhysicalBasis,
            "allocation_key",
            string.Format(CultureInfo.InvariantCulture, "Allocation by {0} requires the {0} on every item; missing for: {1}.", key, string.Join(", ", skus)),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["key"] = key, ["items"] = string.Join(", ", skus) });

    /// <summary>
    /// Creates the refusal of an allocation that no receipt layer has a basis for.
    /// </summary>
    /// <param name="key">The allocation key.</param>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException NoPositiveBasis(string key) =>
        new(
            NoBasis,
            "allocation_key",
            string.Format(CultureInfo.InvariantCulture, "No target receipt line has a basis greater than zero for allocation key [{0}].", key),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["key"] = key });

    /// <summary>
    /// Creates the refusal of a valuation change dated inside a closed inventory period.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <param name="field">The field that holds the date.</param>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException InClosedPeriod(DateOnly date, string field) =>
        new(
            PeriodClosed,
            field,
            string.Format(CultureInfo.InvariantCulture, "The inventory period containing {0:yyyy-MM-dd} is closed: a valuation change cannot be dated in it.", date),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["date"] = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });

    /// <summary>
    /// Creates the refusal of a user who may not manage the valuation.
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException ValuationDenied() =>
        new(PermissionDenied, "This action needs the permission inventory.valuation.manage.");
}
