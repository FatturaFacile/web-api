// <copyright file="RmaEngineDocumentTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.RmaEngine;

/// <summary>
/// The documents and movements an RMA generates along its lifecycle (Laravel enum "RmaDocumentType"), so the workbench can navigate to them.
/// </summary>
public static class RmaEngineDocumentTypes
{
    /// <summary>The prepaid return waybill.</summary>
    public const string ReturnLabel = "return_label";

    /// <summary>A stock movement of the returned goods.</summary>
    public const string StockMovement = "stock_movement";

    /// <summary>A supplier return drafted from an inspection.</summary>
    public const string SupplierReturn = "supplier_return";

    /// <summary>The credit note of the refund.</summary>
    public const string CreditNote = "credit_note";

    /// <summary>The return receipt of a point of sale.</summary>
    public const string PosReturnReceipt = "pos_return_receipt";

    /// <summary>The refund payment.</summary>
    public const string RefundPayment = "refund_payment";

    /// <summary>The order of a replacement shipment.</summary>
    public const string ReplacementOrder = "replacement_order";

    /// <summary>A gift card or store credit transaction.</summary>
    public const string GiftCardTransaction = "gift_card_transaction";

    /// <summary>The reversal of a commission.</summary>
    public const string CommissionReversal = "commission_reversal";

    /// <summary>The reversal of loyalty points.</summary>
    public const string LoyaltyReversal = "loyalty_reversal";

    /// <summary>The maximum length of a document type.</summary>
    public const int MaxLength = 30;
}
