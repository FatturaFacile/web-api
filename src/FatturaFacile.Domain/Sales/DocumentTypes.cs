// <copyright file="DocumentTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The document types that have a numbering series and their default prefixes (Laravel "DocumentNumberingService").
/// </summary>
public static class DocumentTypes
{
    /// <summary>
    /// The sales quote.
    /// </summary>
    public const string Quote = "quote";

    /// <summary>
    /// The sales order.
    /// </summary>
    public const string SalesOrder = "sales_order";

    /// <summary>
    /// The delivery note.
    /// </summary>
    public const string DeliveryNote = "delivery_note";

    /// <summary>
    /// The sales invoice.
    /// </summary>
    public const string Invoice = "invoice";

    /// <summary>
    /// The credit note.
    /// </summary>
    public const string CreditNote = "credit_note";

    /// <summary>
    /// The proforma invoice.
    /// </summary>
    public const string Proforma = "proforma";

    /// <summary>
    /// The sales return.
    /// </summary>
    public const string SalesReturn = "sales_return";

    /// <summary>
    /// The series (and the timeline type) of the purchase orders.
    /// </summary>
    public const string PurchaseOrder = "purchase_order";

    /// <summary>
    /// The series (and the timeline type) of the goods receipts.
    /// </summary>
    public const string GoodsReceipt = "goods_receipt";

    /// <summary>
    /// The timeline type of the documents received from suppliers.
    /// </summary>
    public const string PassiveInvoice = "passive_invoice";

    /// <summary>
    /// The self-invoice (reverse-charge purchases invoiced by the buyer).
    /// </summary>
    public const string SelfInvoice = "self_invoice";

    /// <summary>
    /// The series (and the timeline type) of the blanket agreements; Laravel gives it the generic prefix "BLA-".
    /// </summary>
    public const string BlanketAgreement = "blanket_agreement";

    /// <summary>
    /// The series of the billing plans; Laravel gives it the generic prefix "BIL-".
    /// </summary>
    public const string BillingPlan = "billing_plan";

    /// <summary>
    /// The series (and the timeline type) of the purchase requisitions.
    /// </summary>
    public const string PurchaseRequisition = "purchase_requisition";

    /// <summary>
    /// The series (and the timeline type) of the requests for quotation.
    /// </summary>
    public const string Rfq = "rfq";

    /// <summary>
    /// The series of the purchase returns of the procurement module (Laravel prefix "RTV-").
    /// </summary>
    public const string PurchaseReturn = "purchase_return";

    /// <summary>
    /// The series of the landed costs of the procurement module (prefix "LC-").
    /// </summary>
    public const string LandedCost = "landed_cost";

    /// <summary>
    /// The series of the custom transport documents (DDT) of the dropshipments of the procurement module (generic prefix "DRO-").
    /// </summary>
    public const string DropshipDdt = "dropship_ddt";

    /// <summary>
    /// The document type of a stock adjustment of the inventory module.
    /// </summary>
    public const string InventoryAdjustment = "inventory_adjustment";

    /// <summary>
    /// The document type of a physical count session of the inventory module.
    /// </summary>
    public const string InventoryCount = "inventory_count";

    /// <summary>
    /// The document type of a pick list of the inventory module.
    /// </summary>
    public const string InventoryPickList = "pick_list";

    /// <summary>
    /// The document type of a picking wave of the inventory module.
    /// </summary>
    public const string InventoryPickWave = "pick_wave";

    /// <summary>
    /// The document type of a transfer order between two warehouses of the inventory module.
    /// </summary>
    public const string InventoryTransferOrder = "transfer_order";

    /// <summary>
    /// The series of the subscriptions of the subscription billing module (prefix "SUB-").
    /// </summary>
    public const string Subscription = "subscription";

    /// <summary>
    /// The series of the goods receipts of the goods receiving module (prefix "GRN-"; the legacy purchasing receipts use "goods_receipt").
    /// </summary>
    public const string GoodsReceiving = "goods_receiving";

    /// <summary>
    /// The series of the supplier-defect Non-Conformity Reports raised from goods receipts (prefix "NCR-").
    /// </summary>
    public const string GoodsReceivingNcr = "goods_receiving_ncr";

    /// <summary>
    /// The series of the down-payment chains of the down payments module (prefix "DPC-").
    /// </summary>
    public const string DownPaymentChain = "down_payment_chain";

    /// <summary>
    /// The series of the receipts of the earnest money and security deposits of the down payments module (prefix "CAP-").
    /// </summary>
    public const string DepositReceipt = "deposit_receipt";

    /// <summary>
    /// A lease contract of the lessee.
    /// </summary>
    public const string Lease = "lease";

    /// <summary>A customs declaration (its trader declaration number).</summary>
    public const string CustomsDeclaration = "customs_declaration";

    /// <summary>A forwarding dossier of customs.</summary>
    public const string CustomsDossier = "customs_dossier";

    /// <summary>A freight quote of a customs dossier.</summary>
    public const string FreightQuote = "freight_quote";

    /// <summary>Risk of the governance register.</summary>
    public const string GovernanceRisk = "governance_risk";

    /// <summary>Control of the governance library.</summary>
    public const string GovernanceControl = "governance_control";

    /// <summary>Governance finding.</summary>
    public const string GovernanceFinding = "governance_finding";

    /// <summary>Internal audit of governance.</summary>
    public const string GovernanceAudit = "governance_audit";

    /// <summary>Remediation action of a governance finding.</summary>
    public const string GovernanceAction = "governance_action";

    /// <summary>Advance shipping notice of a supplier.</summary>
    public const string SupplierShippingNotice = "supplier_shipping_notice";

    private static readonly Dictionary<string, string> DefaultPrefixes = new(StringComparer.Ordinal)
    {
        [Invoice] = "INV-",
        [CreditNote] = "CN-",
        [SelfInvoice] = "AF-",
        [Proforma] = "PF-",
        [Quote] = "QT-",
        [SalesOrder] = "SO-",
        [DeliveryNote] = "DDT-",
        [SalesReturn] = "RMA-",
        [PurchaseOrder] = "PO-",
        [GoodsReceipt] = "GR-",
        [PurchaseRequisition] = "PR-",
        [Rfq] = "RFQ-",
        [PurchaseReturn] = "RTV-",
        [LandedCost] = "LC-",
        [InventoryAdjustment] = "ADJ-",
        [InventoryCount] = "CNT-",
        [InventoryPickList] = "PICK-",
        [InventoryPickWave] = "WAVE-",
        [InventoryTransferOrder] = "TO-",
        [GoodsReceiving] = "GRN-",
        [GoodsReceivingNcr] = "NCR-",
        [DownPaymentChain] = "DPC-",
        [DepositReceipt] = "CAP-",
        [Lease] = "LS-",
        [CustomsDeclaration] = "CUS-",
        [CustomsDossier] = "DOS-",
        [FreightQuote] = "FRE-",
        [GovernanceRisk] = "RSK-",
        [GovernanceControl] = "CTL-",
        [GovernanceFinding] = "FND-",
        [GovernanceAudit] = "AUD-",
        [GovernanceAction] = "ACT-",
        [SupplierShippingNotice] = "ASN-",
    };

    /// <summary>
    /// Gets the document types a numbering series can be configured for, in the order the settings screen lists them.
    /// </summary>
    public static IReadOnlyList<string> Numbered { get; } =
    [
        Invoice,
        CreditNote,
        SelfInvoice,
        Proforma,
        Quote,
        SalesOrder,
        DeliveryNote,
        SalesReturn,
        PurchaseOrder,
        GoodsReceipt,
    ];

    /// <summary>
    /// Gets the prefix a series gets when it is created without one: the configured one, else the first three letters
    /// of the type in upper case followed by a dash.
    /// </summary>
    /// <param name="documentType">The document type.</param>
    /// <returns>The prefix.</returns>
    public static string DefaultPrefix(string documentType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(documentType);
        return DefaultPrefixes.TryGetValue(documentType, out var prefix)
            ? prefix
            : documentType[..Math.Min(3, documentType.Length)].ToUpperInvariant() + "-";
    }

    /// <summary>
    /// Formats a number as the document shows it: prefix, fiscal year and the sequential number padded to the width of
    /// the series ("QT-2026-0007").
    /// </summary>
    /// <param name="prefix">The series prefix.</param>
    /// <param name="fiscalYear">The fiscal year.</param>
    /// <param name="sequentialNumber">The sequential number.</param>
    /// <param name="padding">The width of the series.</param>
    /// <returns>The formatted number.</returns>
    public static string FormatNumber(string prefix, int fiscalYear, int sequentialNumber, int padding)
    {
        ArgumentNullException.ThrowIfNull(prefix);
        var sequence = sequentialNumber.ToString(CultureInfo.InvariantCulture).PadLeft(padding, '0');
        return $"{prefix}{fiscalYear.ToString(CultureInfo.InvariantCulture)}-{sequence}";
    }
}
