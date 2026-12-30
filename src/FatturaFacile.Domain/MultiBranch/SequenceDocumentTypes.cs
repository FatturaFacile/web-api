// <copyright file="SequenceDocumentTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.MultiBranch;

/// <summary>The document types of the sectional sequences, identical to the Laravel enum values.</summary>
public static class SequenceDocumentTypes
{
    /// <summary>Sales invoices.</summary>
    public const string SalesInvoice = "SalesInvoice";

    /// <summary>Credit notes.</summary>
    public const string CreditNote = "CreditNote";

    /// <summary>Delivery notes (DDT).</summary>
    public const string DeliveryNote = "DeliveryNote_DDT";

    /// <summary>Point of sale receipts.</summary>
    public const string PosReceipt = "PosReceipt";

    /// <summary>Internal transfer invoices between separate activities (Art. 36).</summary>
    public const string InternalTransferInvoice = "InternalTransferInvoice_Art36";

    /// <summary>Gets every document type.</summary>
    public static IReadOnlyList<string> All { get; } = [SalesInvoice, CreditNote, DeliveryNote, PosReceipt, InternalTransferInvoice];
}
