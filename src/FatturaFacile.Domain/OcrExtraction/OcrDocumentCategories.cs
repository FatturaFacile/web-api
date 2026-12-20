// <copyright file="OcrDocumentCategories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OcrExtraction;

/// <summary>The kinds of document the extraction understands.</summary>
public static class OcrDocumentCategories
{
    /// <summary>An invoice of a supplier.</summary>
    public const string SupplierInvoice = "supplier_invoice";

    /// <summary>A credit note of a supplier.</summary>
    public const string CreditNote = "credit_note";

    /// <summary>A receipt of an expense.</summary>
    public const string ExpenseReceipt = "expense_receipt";

    /// <summary>A delivery note.</summary>
    public const string DeliveryNote = "delivery_note";

    /// <summary>Any other document.</summary>
    public const string Other = "other";

    /// <summary>Gets every category.</summary>
    public static IReadOnlyList<string> All { get; } = [SupplierInvoice, CreditNote, ExpenseReceipt, DeliveryNote, Other];
}
