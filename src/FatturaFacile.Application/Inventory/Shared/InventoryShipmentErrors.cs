// <copyright file="InventoryShipmentErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Inventory.Shared;

/// <summary>
/// The refusals of the packing lists, the shipment of a pick list and the invoice of a repair. The code of each error is also the suffix of
/// its translation key "problems.{code}".
/// </summary>
public static class InventoryShipmentErrors
{
    /// <summary>The code of the refusal to pack a list that is packed already.</summary>
    public const string AlreadyPacked = "inventory_packing_already_packed";

    /// <summary>The code of the refusal to pack a list with nothing picked.</summary>
    public const string NothingPicked = "inventory_packing_nothing_picked";

    /// <summary>The code of the refusal of a package that holds more than was picked.</summary>
    public const string PackageTooMuch = "inventory_packing_package_too_much";

    /// <summary>The code of the refusal of goods that are in no package.</summary>
    public const string GoodsUnpacked = "inventory_packing_goods_unpacked";

    /// <summary>The code of the refusal to ship a list that is not completed or is shipped already.</summary>
    public const string NotShippable = "inventory_shipment_not_shippable";

    /// <summary>The code of the refusal to ship a list that is not the one of a sales order.</summary>
    public const string NotSalesOrder = "inventory_shipment_not_sales_order";

    /// <summary>The code of the refusal to ship picks that were not staged.</summary>
    public const string PicksNotStaged = "inventory_shipment_picks_not_staged";

    /// <summary>The code of the refusal to ship more than the order has open.</summary>
    public const string MoreThanOrdered = "inventory_shipment_more_than_ordered";

    /// <summary>The code of the refusal to ship an item that is not a catalog product.</summary>
    public const string ItemNotProduct = "inventory_shipment_item_not_product";

    /// <summary>The code of the refusal to invoice a repair under warranty.</summary>
    public const string RepairUnderWarranty = "inventory_repair_under_warranty";

    /// <summary>The code of the refusal to invoice a repair that is not finished.</summary>
    public const string RepairNotFinished = "inventory_repair_not_finished";

    /// <summary>The code of the refusal to invoice a part that never left stock.</summary>
    public const string RepairPartNotIssued = "inventory_repair_part_not_issued";

    /// <summary>The code of the refusal to invoice a part without price.</summary>
    public const string RepairPartNoPrice = "inventory_repair_part_no_price";

    /// <summary>The code of the refusal to invoice a repair with nothing to invoice.</summary>
    public const string RepairNothingToInvoice = "inventory_repair_nothing_to_invoice";

    /// <summary>
    /// Creates the refusal to pack a list that is packed already.
    /// </summary>
    /// <param name="number">The pick list number.</param>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException AlreadyPackedList(string number) =>
        new(AlreadyPacked, string.Format(CultureInfo.InvariantCulture, "Pick list [{0}] is already packed.", number), new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number });

    /// <summary>
    /// Creates the refusal to pack a list with nothing picked.
    /// </summary>
    /// <param name="number">The pick list number.</param>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException NothingPickedOn(string number) =>
        new(NothingPicked, string.Format(CultureInfo.InvariantCulture, "Nothing was picked on list [{0}].", number), new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number });

    /// <summary>
    /// Creates the refusal of a package that holds more than was picked of an item.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException PackageHoldsTooMuch() =>
        new(PackageTooMuch, "A package holds more than was picked of an item.");

    /// <summary>
    /// Creates the refusal of picked goods that are in no package.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException GoodsInNoPackage() =>
        new(GoodsUnpacked, "Some picked goods are in no package.");

    /// <summary>
    /// Creates the refusal to ship a list that is not a completed, unshipped one.
    /// </summary>
    /// <param name="status">The status of the list.</param>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException ListNotShippable(string status) =>
        new(
            NotShippable,
            string.Format(CultureInfo.InvariantCulture, "Only a completed pick list that is not shipped yet can be confirmed for shipment (status [{0}]).", status),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>
    /// Creates the refusal to ship a list that is not the one of a sales order.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException ListNotOfSalesOrder() =>
        new(NotSalesOrder, "Only the pick list of a sales order can be shipped with a delivery note.");

    /// <summary>
    /// Creates the refusal to ship picks that were not staged.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException PicksWithoutStaging() =>
        new(PicksNotStaged, "Some picks were confirmed without a staging bin: their stock already left and cannot be shipped again with a delivery note.");

    /// <summary>
    /// Creates the refusal to ship more than the order has open.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException MoreThanOpen() =>
        new(MoreThanOrdered, "More was picked than the sales order still has open.");

    /// <summary>
    /// Creates the refusal to ship an item that is not a catalog product.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException ItemIsNoProduct() =>
        new(ItemNotProduct, "A picked item is not a catalog product: it cannot appear on a delivery note.");

    /// <summary>
    /// Creates the refusal to invoice a repair under warranty.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException UnderWarranty() =>
        new(RepairUnderWarranty, "A repair under warranty is not invoiced to the customer.");

    /// <summary>
    /// Creates the refusal to invoice a repair that is not finished.
    /// </summary>
    /// <param name="status">The status of the repair.</param>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException NotFinished(string status) =>
        new(
            RepairNotFinished,
            string.Format(CultureInfo.InvariantCulture, "A repair in status [{0}] is not finished and cannot be invoiced.", status),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>
    /// Creates the refusal to invoice a spare part that never left stock.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException PartNeverIssued() =>
        new(RepairPartNotIssued, "A spare part of this repair never left stock: it cannot be invoiced.");

    /// <summary>
    /// Creates the refusal to invoice a spare part without sale price.
    /// </summary>
    /// <param name="name">The name of the part.</param>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException PartWithoutPrice(string name) =>
        new(
            RepairPartNoPrice,
            string.Format(CultureInfo.InvariantCulture, "State the sale price of the spare part [{0}].", name),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["name"] = name });

    /// <summary>
    /// Creates the refusal to invoice a repair with neither labour nor parts.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException NothingToInvoice() =>
        new(RepairNothingToInvoice, "This repair has neither labour nor parts to invoice.");
}
