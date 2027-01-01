// <copyright file="ConsignmentVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ConsignmentStock;

/// <summary>
/// The codes stored by the consignment stock (Laravel "ConsignmentStock" enums).
/// </summary>
public static class ConsignmentVocabulary
{
    /// <summary>Our goods held by a customer.</summary>
    public const string Outbound = "outbound_at_customer";

    /// <summary>Goods of a supplier held by us.</summary>
    public const string Inbound = "inbound_from_supplier";

    /// <summary>Consignment or call-off stock.</summary>
    public const string CallOffStock = "consignment_call_off_stock";

    /// <summary>Goods on approval or trial.</summary>
    public const string GoodsOnApproval = "goods_on_approval";

    /// <summary>Loan for use.</summary>
    public const string LoanForUse = "loan_for_use";

    /// <summary>Italian and EU rules.</summary>
    public const string ItalyEu = "IT_EU";

    /// <summary>Swiss rules.</summary>
    public const string Switzerland = "CH";

    /// <summary>Agreement in force.</summary>
    public const string Active = "active";

    /// <summary>Agreement on hold.</summary>
    public const string Suspended = "suspended";

    /// <summary>Agreement ended.</summary>
    public const string Terminated = "terminated";

    /// <summary>Lot not yet touched.</summary>
    public const string LotOpen = "open";

    /// <summary>Lot partly consumed or returned.</summary>
    public const string LotPartiallyConsumed = "partially_consumed";

    /// <summary>Lot with nothing left.</summary>
    public const string LotClosed = "closed";

    /// <summary>Lot invoiced at the statutory deadline.</summary>
    public const string LotExpiredInvoiced = "expired_invoiced";

    /// <summary>Consumption declared by the partner.</summary>
    public const string PeriodicDeclaration = "periodic_declaration";

    /// <summary>Consumption derived from a shelf count.</summary>
    public const string ShelfDifferenceInventory = "shelf_difference_inventory";

    /// <summary>Invoice of the statutory deadline.</summary>
    public const string ExpiryAutoInvoice = "expiry_auto_invoice";

    /// <summary>Declaration in progress.</summary>
    public const string Draft = "draft";

    /// <summary>Declaration with its document.</summary>
    public const string Posted = "posted";

    /// <summary>Goods sent to the warehouse of the partner.</summary>
    public const string Dispatch = "dispatch";

    /// <summary>Goods consumed or accepted.</summary>
    public const string Consumption = "consumption";

    /// <summary>Goods given back.</summary>
    public const string Return = "return";

    /// <summary>Goods invoiced at the deadline.</summary>
    public const string ExpiryInvoice = "expiry_invoice";

    /// <summary>INTRA 1-sexies summary statement.</summary>
    public const string Intra1Sexies = "intra_1_sexies";

    /// <summary>INTRA 2-quinquies summary statement.</summary>
    public const string Intra2Quinquies = "intra_2_quinquies";

    /// <summary>More than thirty days left.</summary>
    public const string Green = "green";

    /// <summary>At most thirty days left.</summary>
    public const string Amber = "amber";

    /// <summary>At most seven days left.</summary>
    public const string Red = "red";

    /// <summary>The generated document is a sales invoice.</summary>
    public const string SalesInvoiceDocument = "sales_invoice";

    /// <summary>The generated document is a purchase order.</summary>
    public const string PurchaseOrderDocument = "purchase_order";

    /// <summary>The consumed quantity is declared.</summary>
    public const string DirectMode = "direct";

    /// <summary>The consumed quantity is the shelf difference.</summary>
    public const string ShelfDifferenceMode = "shelf_difference";

    /// <summary>Gets the directions.</summary>
    public static IReadOnlyList<string> Directions { get; } = [Outbound, Inbound];

    /// <summary>Gets the agreement types.</summary>
    public static IReadOnlyList<string> AgreementTypes { get; } = [CallOffStock, GoodsOnApproval, LoanForUse];

    /// <summary>Gets the jurisdictions.</summary>
    public static IReadOnlyList<string> Jurisdictions { get; } = [ItalyEu, Switzerland];

    /// <summary>Gets the agreement statuses.</summary>
    public static IReadOnlyList<string> AgreementStatuses { get; } = [Active, Suspended, Terminated];

    /// <summary>Gets the lot statuses.</summary>
    public static IReadOnlyList<string> LotStatuses { get; } = [LotOpen, LotPartiallyConsumed, LotClosed, LotExpiredInvoiced];

    /// <summary>Gets the statuses of a lot that still holds goods.</summary>
    public static IReadOnlyList<string> OpenLotStatuses { get; } = [LotOpen, LotPartiallyConsumed];

    /// <summary>Gets the declaration types.</summary>
    public static IReadOnlyList<string> DeclarationTypes { get; } = [PeriodicDeclaration, ShelfDifferenceInventory, ExpiryAutoInvoice];

    /// <summary>Gets the register movement types.</summary>
    public static IReadOnlyList<string> MovementTypes { get; } = [Dispatch, Consumption, Return, ExpiryInvoice];

    /// <summary>Gets the INTRA sections.</summary>
    public static IReadOnlyList<string> IntrastatSections { get; } = [Intra1Sexies, Intra2Quinquies];

    /// <summary>Gets the traffic lights.</summary>
    public static IReadOnlyList<string> TrafficLights { get; } = [Green, Amber, Red];

    /// <summary>Gets the consumption modes.</summary>
    public static IReadOnlyList<string> ConsumptionModes { get; } = [DirectMode, ShelfDifferenceMode];
}
